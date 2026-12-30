using System.Collections.Immutable;
using Timberborn.BaseComponentSystem;
using Timberborn.BlockSystem;
using Timberborn.BlueprintSystem;
using Timberborn.CoreUI;
using Timberborn.Effects;
using Timberborn.EntityPanelSystem;
using Timberborn.EntitySystem;
using Timberborn.EnterableSystem;
using Timberborn.GoodConsumingBuildingSystem;
using Timberborn.Localization;
using Timberborn.MechanicalSystem;
using Timberborn.NeedSystem;
using Timberborn.Particles;
using Timberborn.TickSystem;
using Timberborn.TimeSystem;
using UnityEngine.UIElements;

namespace HousesAndDecorations
{
    /// <summary>A home that also fills a need of its own while its stove burns or its boiler has power.</summary>
    public record HouseDecorCosyHomeSpec : ComponentSpec
    {
        [Serialize] public string NeedId { get; init; }
        [Serialize] public float PointsPerHour { get; init; }
        [Serialize] public string WarmLocKey { get; init; }
        [Serialize] public string ColdLocKey { get; init; }
        [Serialize] public ImmutableArray<string> SmokeIds { get; init; }
    }

    /// <summary>Beavers only go inside a home to sleep, so whoever is inside gets the need. The need isn't one of the home's sleep effects,
    /// because those are fixed and this one depends on the warmth. A cold home isn't blocked: the game would send everyone in it away.</summary>
    public sealed class HouseDecorCosyHome : TickableComponent, IAwakableComponent, IInitializableEntity, IFinishedStateListener
    {
        private readonly IDayNightCycle _dayNightCycle;
        private Enterable _enterable;
        private GoodConsumingBuilding _stove;
        private MechanicalBuilding _boiler;
        private ParticlesRunner _smoke;

        public HouseDecorCosyHome(IDayNightCycle dayNightCycle) => _dayNightCycle = dayNightCycle;

        internal HouseDecorCosyHomeSpec Spec { get; private set; }

        /// <summary>From 0 (cold) to 1; a boiler that gets half its power warms half as well.</summary>
        internal float Warmth => _stove ? (_stove.IsConsuming ? 1f : 0f) : _boiler && _boiler.ActiveAndPowered ? _boiler.Efficiency : 0f;

        public void Awake()
        {
            Spec = GetComponent<HouseDecorCosyHomeSpec>();
            _enterable = GetComponent<Enterable>();
            _stove = GetComponent<GoodConsumingBuilding>();
            _boiler = GetComponent<MechanicalBuilding>();
            DisableComponent();
        }

        public void InitializeEntity()
        {
            if (!Spec.SmokeIds.IsDefaultOrEmpty) _smoke = GetComponent<ParticlesCache>().GetParticlesRunner(Spec.SmokeIds);
        }

        public void OnEnterFinishedState() => EnableComponent();

        public void OnExitFinishedState()
        {
            _smoke?.Stop();
            DisableComponent();
        }

        public override void Tick()
        {
            var warmth = Warmth;
            if (warmth <= 0f)
            {
                _smoke?.Stop();
                return;
            }

            _smoke?.Play();
            if (_enterable.NumberOfEnterersInside == 0) return;
            var effect = new ContinuousEffect(Spec.NeedId, Spec.PointsPerHour * warmth);
            var hours = _dayNightCycle.FixedDeltaTimeInHours;
            foreach (var sleeper in _enterable.EnterersInside)
            {
                var needs = sleeper.GetComponent<NeedManager>();
                if (needs && needs.HasNeed(Spec.NeedId)) needs.ApplyEffect(effect, hours);
            }
        }
    }

    /// <summary>One line in the window of such a home: whether sleeping there fills the need right now.</summary>
    public sealed class CosyHomeFragment : IEntityPanelFragment
    {
        private readonly ILoc _loc;
        private readonly VisualElement _root = BuildingKit.PanelStyle.Box();
        private readonly Label _text = BuildingKit.PanelStyle.Text();
        private HouseDecorCosyHome _home;
        private BlockObject _building;
        private string _shownKey;

        public CosyHomeFragment(ILoc loc) => _loc = loc;

        public VisualElement InitializeFragment()
        {
            _root.name = "CosyHomeLine";   // our game checks read the window by this name
            _root.Add(_text);
            return _root;
        }

        public void ShowFragment(BaseComponent entity)
        {
            _home = entity.GetComponent<HouseDecorCosyHome>();
            _building = _home ? entity.GetComponent<BlockObject>() : null;
            UpdateFragment();
        }

        public void ClearFragment()
        {
            _home = null;
            _building = null;
            _root.ToggleDisplayStyle(false);
        }

        public void UpdateFragment()
        {
            var visible = _home && _building.IsFinished;
            _root.ToggleDisplayStyle(visible);
            if (!visible) return;
            var key = _home.Warmth > 0f ? _home.Spec.WarmLocKey : _home.Spec.ColdLocKey;
            if (key == _shownKey) return;
            _shownKey = key;
            _text.text = _loc.T(key);
        }
    }
}

using SAXS.Domain.Bases;
using SAXS.Domain.Geometry;

namespace SAXS.Domain.Areas
{
    /// <summary>
    /// Сферическая область
    /// </summary>
    public class SphereArea : AreaBase
    {
        /// <summary>
        /// Радиус область
        /// </summary>
        public double Radius { get; }

        public SphereArea(Vector3 position, double radius, int series, int particlesCount)
            : base(position, series, particlesCount) { }

        public override bool Contains(ParticleBase particle)
        {
            return Position.DistanceTo(particle.Position) + particle.OuterSphereRadius <= Radius;
        }
    }
}

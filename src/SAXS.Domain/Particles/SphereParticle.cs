using SAXS.Domain.Bases;
using SAXS.Domain.Geometry;

namespace SAXS.Domain.Particles
{
    /// <summary>
    /// Сферическая частица
    /// </summary>
    public class SphereParticle : ParticleBase
    {
        /// <summary>
        /// Радиус сферы
        /// </summary>
        public double Radius { get; }

        public override double OuterSphereRadius => Radius;

        public override double InnerSphereRadius => Radius;

        public SphereParticle(double radius, Vector3 position)
            : base(position)
        {
            Radius = radius;
        }

        protected override bool VerticesIntersect(ParticleBase particle)
        {
            throw new NotImplementedException();
        }
    }
}

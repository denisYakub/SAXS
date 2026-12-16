using SAXS.Domain.Geometry;
using SAXS.Domain.Interfaces;

namespace SAXS.Domain.Bases
{
    /// <summary>
    /// Базовая область
    /// </summary>
    public abstract class AreaBase : IArea
    {
        /// <summary>
        /// Список частиц в области
        /// </summary>
        public IList<IParticle> Particles { get; }

        /// <summary>
        /// Максимально число частиц в области
        /// </summary>
        public int ParticlesCount { get; }

        public Vector3 Position { get; }

        public AreaBase(Vector3 position, int series, int particlesCount)
        {
            Particles = new List<IParticle>(particlesCount);
            ParticlesCount = particlesCount;
            Position = position;
        }

        public abstract bool Contains(ParticleBase particle);
    }
}

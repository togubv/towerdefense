using Leopotam.Ecs;
using UnityEngine;

namespace TD
{
    public class UnitView : MonoBehaviour
    {
        public EcsEntity entity;
        public Animator animator;
        public MeshRenderer meshR;
        public Material[] slowMaterials;

        private Material[] _baseMaterials;

        public void ToggleSlowEffect(bool toggle)
        {
            if (toggle)
            {
                meshR.materials = slowMaterials;
            }
            else
            {
                meshR.materials = _baseMaterials;
            }
        }

        private void Awake()
        {
            _baseMaterials = meshR.materials;
        }
    }
}

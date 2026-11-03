using UnityEngine;

namespace TD
{
    public class UIView : MonoBehaviour
    {
        protected virtual void OnEnable()
        {
            AddHandlers();
        }

        protected virtual void OnDisable()
        {
            RemoveHandlers();
        }

        protected virtual void AddHandlers()
        {

        }

        protected virtual void RemoveHandlers()
        {

        }
    }
}
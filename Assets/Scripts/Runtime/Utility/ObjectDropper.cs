using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Runtime.Utility
{
    [AddComponentMenu("Utility/Object Dropper")]
    public class ObjectDropper : MonoBehaviour
    {
        #region Public Variables
        [Header("References")]
        [SerializeField] private Transform m_DropPosition;
        [SerializeField] private List<MonoBehaviour> m_ObjectsToDropPrefabs = new();
        #endregion

        #region Private Variables
        private List<IDrop> _dropObjects = new();
        #endregion

        #region Behaviour Callbacks
        private void Awake()
        {
            _dropObjects = m_ObjectsToDropPrefabs
                .Select(dropPrefab => dropPrefab.GetComponent<IDrop>())
                .ToList();
        }
        #endregion

        #region Public Methods
        public void Drop(int index)
        {
            if (index < 0 || index >= _dropObjects.Count)
                return;

            var prefab = (MonoBehaviour)_dropObjects[index];
            var dropObj = Instantiate(prefab, m_DropPosition.position, Quaternion.identity);
            dropObj.GetComponent<IDrop>()?.DropAt(m_DropPosition.position);
        }

        public void DropAll()
        {
            foreach (var dropPrefab in _dropObjects)
            {
                var prefab = (MonoBehaviour)dropPrefab;
                var dropObj = Instantiate(prefab, m_DropPosition.position, Quaternion.identity);
                dropObj.GetComponent<IDrop>()?.DropAt(m_DropPosition.position);
            }
        }
        #endregion
    }
}
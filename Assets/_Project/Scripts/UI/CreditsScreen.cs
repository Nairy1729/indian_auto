using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace AutoSim.UI
{
    public sealed class CreditsScreen : MonoBehaviour
    {
        [SerializeField] GameObject _root;
        [SerializeField] Text _body;
        [SerializeField] CreditsCatalog _catalog;

        public void Show()
        {
            if (_root != null)
                _root.SetActive(true);
            if (_body == null)
                return;
            if (_catalog == null || _catalog.Entries == null || _catalog.Entries.Length == 0)
            {
                _body.text = "No third-party licences yet.";
                return;
            }

            var sb = new StringBuilder();
            for (int i = 0; i < _catalog.Entries.Length; i++)
            {
                sb.AppendLine(_catalog.Entries[i].Package);
                sb.AppendLine(_catalog.Entries[i].Body);
                sb.AppendLine();
            }

            _body.text = sb.ToString();
        }

        public void Hide()
        {
            if (_root != null)
                _root.SetActive(false);
        }
    }
}

using UnityEngine;

namespace Game.Scripts.UI.TabContext
{
    public class TabCloser : Tab
    {
        protected override void OnClick()
        {
            base.OnClick();
            
            foreach (var view in Views)
                view.gameObject.SetActive(false);
            
            foreach (var view in CommonViews)
                view.gameObject.SetActive(true);
        }
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DouyinSidePanel : MonoBehaviour
{

    public Button sideBarButton;

    private IEnumerator Start()
    {
        //sideBarButton.gameObject.SetActive(false);
        var i = PaoPao.Game.GetInt("DouyinSideAward", 0);
        if (i == 1)
        {
            PaoPao.Game.Scene.DouyinSideAward = true;
        }

        yield return new WaitForSeconds(0.2f);
        if (PaoPao.Game.Scene.IsSidebar == false)//如果不是从侧边栏进来
        {
            var DouyinSideAward = PaoPao.Game.GetInt("DouyinSideAward", 0);//如果没拿过奖励
            if (DouyinSideAward == 0)
            {
                sideBarButton.gameObject.SetActive(true);

            }
        }
    }

    public void OnClickEnterSide()
    {
        transform.Find("Root").gameObject.SetActive(false);
        PaoPao.Game.Scene.NavigateToScene(() =>
        {
            if (!PaoPao.Game.Scene.DouyinSideAward)
            {
                PaoPao.ModuleManager.Instance.GetModule<PaoPao.TiliModule>().AddTili(2);
                PaoPao.Game.SetInt("DouyinSideAward", 1);
                PaoPao.Game.Scene.DouyinSideAward = true;
            }
            //sideBarButton.gameObject.SetActive(false);
        });
    }

}

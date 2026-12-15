using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using PaoPao;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class AdTestPanel : MonoBehaviour
{
    private static readonly string[] IpEndpoints =
    {
        "https://myip.ipip.net",
        "https://ifconfig.me/ip",
        "https://api.ip.sb/ip",
        "https://ipv4.icanhazip.com",
        "https://ip.3322.net"
    };

    private Text timer;
    private Text count;
    private Text openId;
    private Text ip;
    private float nextRefresh;
    private Game adGame;

    private void Awake()
    {
        timer = transform.Find("Timer")?.GetComponent<Text>();
        count = transform.Find("Count")?.GetComponent<Text>();
        openId = transform.Find("OpenId")?.GetComponent<Text>();
        ip = transform.Find("IP")?.GetComponent<Text>();
        transform.Find("BtnCopy")?.GetComponent<Button>()?.onClick.AddListener(CopyOpenId);
        transform.Find("BtnClose")?.GetComponent<Button>()?.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        adGame = Game.Scene;
        adGame.SetAdTestPanelVisible(true);
        if (ip != null) StartCoroutine(ResolvePublicIp());
        Refresh();
    }

    private void OnDisable()
    {
        if (adGame != null) adGame.SetAdTestPanelVisible(false);
        adGame = null;
    }

    private void Update()
    {
        if (Time.realtimeSinceStartup >= nextRefresh) Refresh();
    }

    private void Refresh()
    {
        nextRefresh = Time.realtimeSinceStartup + 0.2f;
        int seconds = AdButton.RewardedAdRemainingSeconds;
        if (timer != null)
            timer.text = $"倒计时{seconds}秒";
        if (count != null)
            count.text = $"点击{Game.Scene.GetRewardedAdCompletedCount()}次";
        if (openId != null)
            openId.text = $"openId:{Game.Scene.OpenId ?? "未获取"}";
    }

    private void CopyOpenId()
    {
        string value = Game.Scene.OpenId;
        if (string.IsNullOrEmpty(value))
        {
            NoticeTextPanel.SetText("OpenID 尚未获取");
            return;
        }
#if UNITY_EDITOR
        GUIUtility.systemCopyBuffer = value;
        NoticeTextPanel.SetText("OpenID 已复制");
#else
        TTSDK.TT.SetClipboardData(value, (ok, _) =>
            NoticeTextPanel.SetText(ok ? "OpenID 已复制" : "OpenID 复制失败"));
#endif
    }

    private void Close()
    {
        gameObject.SetActive(false);
    }

    private IEnumerator ResolvePublicIp()
    {
        ip.text = "IP:获取中";
        for (int i = 0; i < IpEndpoints.Length; i++)
        {
            using (var request = UnityWebRequest.Get(IpEndpoints[i]))
            {
                request.timeout = 5;
                yield return request.SendWebRequest();
                if (request.result != UnityWebRequest.Result.Success) continue;

                string value = request.downloadHandler.text.Trim();
                string location = "";
                if (i == 0)
                {
                    var match = Regex.Match(value, @"IP\s*[：:]\s*(\S+)\s+来自(?:于)?\s*[：:]\s*(.+)");
                    if (!match.Success) continue;
                    value = match.Groups[1].Value;
                    location = match.Groups[2].Value.Trim();
                }

                if (!IPAddress.TryParse(value, out var address) ||
                    address.AddressFamily != AddressFamily.InterNetwork) continue;

                ip.text = string.IsNullOrEmpty(location) ? $"IP:{address}" : $"IP:{address} {location}";
                yield break;
            }
        }

        ip.text = "IP获取失败";
    }
}

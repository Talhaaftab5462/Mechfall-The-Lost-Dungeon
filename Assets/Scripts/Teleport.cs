using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

public class Teleport : MonoBehaviour
{
    public GameUI_Manager UIgm;
    public VisualEffect teleport;
    private void OnTriggerEnter(Collider other) { TryTeleport(other); }
    private void OnTriggerStay(Collider other) { TryTeleport(other); }
    private void TryTeleport(Collider other)
    {
        if (!other.CompareTag("Player") || UIgm == null || UIgm.GM == null) return;
        if (!UIgm.GM.TryBeginLevelTransition()) return;
        if (teleport != null) teleport.Play();
        StartCoroutine(Delayed());
    }
    private IEnumerator Delayed()
    {
        yield return new WaitForSecondsRealtime(0.7f);
        UIgm.GM.LoadNextLevel();
    }
}

using UnityEngine;

// Unit 2, Lecture 6, Section 3.
//
// This class is the whole argument for events, and it is almost empty on
// purpose. When you are done, read it again and notice what it does NOT
// have: no line anywhere else in the project calls it, and nothing else
// mentions it. Delete the file and the game still runs.
public class HUD : MonoBehaviour
{
    // TODO 9. Subscribe in OnEnable, unsubscribe in OnDisable. Always both.
    //
        void OnEnable()
        {
            try
            {
                Enemy.OnAnyEnemyDied += ShowKill;
                GameManager.OnRoundChanged += ShowRound;
                GameManager.Instance.onRoundOver.AddListener(ShowSummary);
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to subscribe to events: " + e.Message);
            }
        }
    
        void OnDisable()
        {
            Enemy.OnAnyEnemyDied -= ShowKill;
            GameManager.OnRoundChanged -= ShowRound;
            GameManager.Instance.onRoundOver.RemoveListener(ShowSummary);
        }
    //
    // An event holds a reference to every listener. One that never
    // unsubscribes is kept alive forever and gets called after it should be
    // gone -- which in Unity is a destroyed object answering the phone.

    // TODO 9. The handlers. Their signatures have to match the events:
    //
        private void ShowKill(Enemy e)
        {
            Debug.Log("  HUD: " + e.objectName + " down, +" + e.GetScoreValue() + " points");
        }
    
        private void ShowRound(int r)
        {
            Debug.Log("  HUD: Round " + r + " starting");
        }
    
        private void ShowSummary()
        {
            GameStats.ShowFeed();
            GameStats.Report();
        }
}

using UnityEngine;

public class BottomTrigger : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            var drag = collision.gameObject.GetComponent<DragControll>();
            var drag2 = collision.gameObject.GetComponent<DragControll2>();

            if (drag != null)
            {
                drag.groundHitCount++;
                Debug.Log("تعداد برخورد توپ به زمین: " + drag.groundHitCount);

                drag.PlayHitSound(); // پخش صدا

                if (drag.groundHitCount == 3 && drag.heart1 != null)
                    drag.heart1.SetActive(false);

                if (drag.groundHitCount == 6 && drag.heart2 != null)
                    drag.heart2.SetActive(false);

                if (drag.groundHitCount == 9 && drag.heart3 != null)
                {
                    drag.heart3.SetActive(false);
                    Debug.Log("شما باختید!");

                    if (drag.gameOverPanel != null)
                        drag.gameOverPanel.SetActive(true);
                }
            }
            else if (drag2 != null)
            {
                drag2.groundHitCount++;
                Debug.Log("تعداد برخورد توپ به زمین: " + drag2.groundHitCount);

                // پخش صدا برای Level2
                if (drag2.GetComponent<AudioSource>() != null)
                    drag2.GetComponent<AudioSource>().Play();

                if (drag2.groundHitCount == 3 && drag2.heart4 != null)
                    drag2.heart4.SetActive(false);

                if (drag2.groundHitCount == 6 && drag2.heart5 != null)
                    drag2.heart5.SetActive(false);

                if (drag2.groundHitCount == 9 && drag2.heart6 != null)
                {
                    drag2.heart6.SetActive(false);
                    Debug.Log("شما باختید!");

                    if (drag2.gameOverPanel != null)
                        drag2.gameOverPanel.SetActive(true);
                }
            }
        }
    }
}

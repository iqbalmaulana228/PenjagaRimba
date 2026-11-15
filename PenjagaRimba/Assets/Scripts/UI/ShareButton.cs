using UnityEngine;

namespace PenjagaRimba
{
    /// <summary>Tombol "Bagikan" pada Hasil Misi: membuka menu berbagi Android dengan teks pencapaian.</summary>
    public class ShareButton : MonoBehaviour
    {
        public void Share()
        {
            var g = GameManager.I; if (g == null) return;
            string text = "Penjaga Rimba: misi " + g.Current.Title + " selesai dengan " + g.LastStars +
                          " bintang dan Poin Daun " + g.Profile.TotalPoints + ". Ayo selamatkan hutan Nusantara!";
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var intent = new AndroidJavaObject("android.content.Intent"))
            using (var intentClass = new AndroidJavaClass("android.content.Intent"))
            using (var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unity.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                intent.Call<AndroidJavaObject>("setAction", "android.intent.action.SEND");
                intent.Call<AndroidJavaObject>("setType", "text/plain");
                intent.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", text);
                using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Bagikan pencapaian"))
                    activity.Call("startActivity", chooser);
            }
#else
            Debug.Log("Bagikan: " + text);
#endif
        }
    }
}

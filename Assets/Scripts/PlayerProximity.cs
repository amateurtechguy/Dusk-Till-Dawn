
using UnityEngine;

public class PlayerProximitySound : MonoBehaviour
{
    public Transform enemy;
    public AudioSource proximitySound;

    public float maxDistance = 15f;
    public float minDistance = 2f;
    public float maxVolume = 0.8f;

    void Update()
    {
        if (enemy == null || proximitySound == null)
            return;

        float distance = Vector3.Distance(transform.position, enemy.position);

        float volume = Mathf.InverseLerp(maxDistance, minDistance, distance);

        proximitySound.volume = volume * maxVolume;

        if (distance <= maxDistance)
        {
            if (!proximitySound.isPlaying)
                proximitySound.Play();
        }
        else
        {
            if (proximitySound.isPlaying)
                proximitySound.Stop();
        }
    }
}

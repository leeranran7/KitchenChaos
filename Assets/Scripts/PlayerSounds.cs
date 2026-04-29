using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    private Player Player;
    private float footStepTimer;
    private float footStepTimerMax = 0.2f;
    private void Awake()
    {
        Player = GetComponent<Player>();
    }
    private void Update()
    {
        footStepTimer -= Time.deltaTime;
        if (footStepTimer < 0)
        {
            footStepTimer = footStepTimerMax;

            if (Player.IsWalking())
            {
                float volume = 1f;
                SoundManager.Instance.PlayFootStepsSound(Player.transform.position, volume);

            }
        }
    }
}

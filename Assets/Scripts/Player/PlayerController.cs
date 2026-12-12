using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Player.Singleton.Core.Singleton;
using DG.Tweening;

public class PlayerController : Singleton<PlayerController>
{

    //Publics
    [Header("TextPowerUp")]
    public TextMeshPro UITextPowerUp;

    [Header("Coins Collector")]
    public GameObject coinsCollector;

    [Header("Animation")]
    public AnimatorManager animatorManager;

    [Header("Lerp")]
    public Transform target;
    public float lerpSpeed = 5f;

    public float speed = 5f;
    public string tagToCheckEnemy = "Enemy";    
    public string tagToCheckEndLine = "EndLine";

    public bool invincible = false;

    public GameObject endScreen;

    //Privates
    private bool _canRun;
    private Vector3 _position;
    private float _currentSpeed;
    private Vector3 _startPosition;
    private float _baseSpeedToAnimation = 7;

    private void Start()
    {
        _startPosition = transform.position;
        ResetSpeed();
    }

    void Update()
    {
        if (!_canRun) return;

        _position = target.position;
        _position.y = transform.position.y;
        _position.z = transform.position.z;

        transform.position = Vector3.Lerp(transform.position, _position, lerpSpeed * Time.deltaTime);
        transform.Translate(transform.forward * _currentSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.transform.tag == tagToCheckEnemy)
        {
            if (!invincible)
            {
                MoveBack();
                EndGame(AnimatorManager.AnimationType.DEAD);
            }
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.tag == tagToCheckEndLine)
        {
            if(!invincible) EndGame();
        }
    }

    private void MoveBack()
    {
        transform.DOMoveZ(-2, 0.3f).SetRelative();
    }

    private void EndGame(AnimatorManager.AnimationType animationType = AnimatorManager.AnimationType.IDLE)
    {
        _canRun = false;
        endScreen.SetActive(true);
        animatorManager.Play(animationType);
    }

    public void StartToRun()
    {
        _canRun = true;
        animatorManager.Play(AnimatorManager.AnimationType.RUN, _currentSpeed / _baseSpeedToAnimation);
    }

    #region Power Ups
    public void SetPowerUpText(string text)
    {
        UITextPowerUp.text = text;
    }

    public void PowerSpeedUp(float f)
    {
        _currentSpeed = f;
    }

    public void ResetSpeed()
    {
        _currentSpeed = speed;
    }

    public void SetInvincible(bool b)
    {
        invincible = b;
    }

    public void ChangeHeight(float amount, float duration, float animationDuration, Ease ease)
    {
       /*var p = transform.position;
       p.y = _startPosition.y + amount;
       transform.position = p;*/

       transform.DOMoveY(_startPosition.y + amount, animationDuration).SetEase(ease);
       Invoke(nameof(ResetHeight), duration);
    }

    public void ResetHeight(float animationDuration)
    {
        transform.DOMoveY(_startPosition.y, animationDuration);
    }

    public void ChangeCoinsCollectorSize(float amount)
    {
        coinsCollector.transform.localScale = Vector3.one * amount;
    }
    #endregion

}

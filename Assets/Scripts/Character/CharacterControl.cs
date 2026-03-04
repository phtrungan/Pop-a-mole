using DG.Tweening.Core.Easing;
using Spine.Unity;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterControl : FSMSystem
{
    public float peakTime;
    public bool isHide;
    public bool isHit;
    public bool isDone;
    public ConfigCharacterRecord configCharacter;
    public RectTransform charRectTransform; // Kéo object UI Image của con chuột vào đây
    public float moveSpeed; // Tốc độ cho UI thường cần giá trị lớn hơn
    public SkeletonGraphic skeletonGraphic;
    public Vector2 peakPosition;
    public Vector2 startPosition;
    public int hp;
    public Transform _mouseHidePlace;
    public GameManager gameManager;
    public int holeIndexes;

    public virtual void Setup(ConfigCharacterRecord cf = null)
    {
        configCharacter = cf;
        peakTime = configCharacter.PeakTime;
        isHide = false;
        isDone = false;
        hp = cf.HP;
        charRectTransform.anchoredPosition = new Vector2(0, 0);
        float imageHeight = charRectTransform.rect.height;
        peakPosition = new Vector2(0, 0);
        startPosition = new Vector2(0, -250);
        moveSpeed = 300f;
    }

    public virtual void OnDone()
    {

    }

    public virtual void OnHit()
    {

    }

    public bool CheckChance(float percent)
    {
        // Random.Range(0f, 100f) sẽ trả về giá trị ngẫu nhiên từ 0.0 đến 100.0
        // Nếu giá trị ngẫu nhiên nhỏ hơn hoặc bằng tỷ lệ đưa vào => Thành công (True)
        return UnityEngine.Random.Range(0f, 100f) <= percent;
    }

}

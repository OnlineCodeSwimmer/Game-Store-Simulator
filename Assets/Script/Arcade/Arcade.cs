using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Arcade : Facility
{
    [Header("Customer Position")]
    public Transform customerPoint;

    [Header("Play Setting")]
    public float minPlayDuration = 20f;
    public float maxPlayDuration = 50f;
    public float pricePerSecond = 0.5f;


    [Header("State Check")]
    public bool isOccupied;

    [Header("Screen Setting")]
    public RawImage screenImage;
    public Texture2D[] gameImages;
    public float imageSwitchInterval = 1f;


    public override bool CanPack()
    {
        return !isOccupied;
    }

    public IEnumerator PlayGame(Customer customer)
    {
        float playTime = Random.Range(minPlayDuration, maxPlayDuration);
        float elapsedTime = 0f;

        screenImage.enabled = true;

        while (elapsedTime < playTime)
        {
            //Switch the image on the Arcade
            int imageIndex = Mathf.FloorToInt(elapsedTime / imageSwitchInterval) % gameImages.Length;
            screenImage.texture = gameImages[imageIndex];

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        //Evaluate
        int playedSeconds = (int)System.Math.Round(playTime,0);
        GameManager.instance.playerController.money += playedSeconds * pricePerSecond;
        isOccupied = false;
        customer.FinishPlayingArcade();
    }



}

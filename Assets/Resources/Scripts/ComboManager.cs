using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ComboManager : MonoBehaviour
{
    public static ComboManager instance;

    public new ParticleSystem particleSystem; // Add reference to the Particle System

    // Replace text-based combo ranks with sprite arrays
    public Sprite[] rankD;  // Assign these in the Inspector with sprites
    public Sprite[] rankC;
    public Sprite[] rankB;
    public Sprite[] rankA;
    public Sprite[] rankS;
    public Sprite[] rankSS;
    public Sprite[] rankSSS;

    private float comboMeter = 0f;
    private float comboDecayRate = 5f;
    private float comboIncreaseRate = 10f;
    private float comboThreshold = 100f;
    private Sprite[] currentComboRankSprites;  // Store the current rank's sprites

    private float comboDecayTimer = 0f;
    private float comboDecayDelay = 3.0f;

    private readonly Dictionary<Sprite[], float> comboRanks = new Dictionary<Sprite[], float>();

    private void Awake()
    {
        if (instance == null) instance = this;

        // Initialize comboRanks with sprites
        comboRanks.Add(rankD, 0f);
        comboRanks.Add(rankC, 25f);
        comboRanks.Add(rankB, 50f);
        comboRanks.Add(rankA, 75f);
        comboRanks.Add(rankS, 100f);
        comboRanks.Add(rankSS, 150f);
        comboRanks.Add(rankSSS, 200f);
    }

    private void Update()
    {
        if (comboDecayTimer > 0)
        {
            comboDecayTimer -= Time.deltaTime;
        }
        else
        {
            DecayComboMeter();
            ResetCombo();
        }

        UpdateComboRank();
    }

    public void AddMatch(int matchSize)
    {
        float multiplier = 1.0f;

        if (currentComboRankSprites == rankC)
            multiplier = 1.1f;
        else if (currentComboRankSprites == rankB)
            multiplier = 1.3f;
        else if (currentComboRankSprites == rankA)
            multiplier = 1.5f;
        else if (currentComboRankSprites == rankS)
            multiplier = 2.0f;
        else if (currentComboRankSprites == rankSSS)
            multiplier = 3.0f;

        int points = Mathf.RoundToInt(matchSize * 10 * multiplier);
        GameEvents.AddScores?.Invoke(points);

        comboMeter += matchSize * comboIncreaseRate;
        comboMeter = Mathf.Clamp(comboMeter, 0, comboThreshold + comboRanks[rankSSS]);
        comboDecayTimer = comboDecayDelay;

        Debug.Log($"Combo Meter: {comboMeter} | Rank: {currentComboRankSprites} | Points awarded: {points} | Multiplier: x{multiplier}");
    }

    private void DecayComboMeter()
    {
        comboMeter -= comboDecayRate * Time.deltaTime;
        comboMeter = Mathf.Clamp(comboMeter, 0, comboThreshold + comboRanks[rankSSS]);
    }

    private void UpdateComboRank()
    {
        foreach (var rank in comboRanks)
        {
            if (comboMeter >= rank.Value)
            {
                currentComboRankSprites = rank.Key;
                UpdateParticleSystem();  // Update the particle system with the new sprite
            }
        }

        Debug.Log($"Current Combo Rank: {currentComboRankSprites}");
    }

    // Reset the combo
    public void ResetCombo()
    {
        comboMeter = 0;
        currentComboRankSprites = rankD;
        Debug.Log("Combo reset!");
        UpdateParticleSystem();  // Reset particle system sprite when combo is reset
    }

    // Update the particle system with the new sprite
    private void UpdateParticleSystem()
    {
        // Access the TextureSheetAnimationModule of the particle system
        var textureSheetAnimation = particleSystem.textureSheetAnimation;

        // Ensure that the current combo rank has sprites to use
        if (currentComboRankSprites != null && currentComboRankSprites.Length > 0)
        {
            Sprite sprite = currentComboRankSprites[0]; // Use the first sprite in the array

            if (sprite != null)
            {
                // Find the index of the sprite in the sprite sheet
                int spriteIndex = FindSpriteIndexInSheet(sprite);

                if (spriteIndex >= 0)
                {
                    // Set the specific frame in the texture sheet animation module
                    textureSheetAnimation.SetSprite(0, sprite);

                    // Optionally set the frame over time if needed
                    textureSheetAnimation.frameOverTime = new ParticleSystem.MinMaxCurve(spriteIndex);

                    Debug.Log($"Updated Particle System with sprite from texture sheet (Frame: {spriteIndex}).");
                }
                else
                {
                    Debug.LogWarning("Sprite not found in the texture sheet.");
                }
            }
        }
    }

    private int FindSpriteIndexInSheet(Sprite sprite)
    {
        // Assuming all sprites in `currentComboRankSprites` are part of the texture sheet
        for (int i = 0; i < currentComboRankSprites.Length; i++)
        {
            if (currentComboRankSprites[i] == sprite)
            {
                return i;  // Return the index of the matching sprite
            }
        }

        return -1; // Return -1 if the sprite was not found
    }
}

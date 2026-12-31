using UnityEngine;
using Oculus.Voice;
using Meta.WitAi.Json;

public class DinoVoiceCommands : MonoBehaviour
{
    [Header("References")]
    public Animator dinoAnimator;
    public AudioSource dinoAudio;
    public AppVoiceExperience voiceExperience;

    [Header("Dinosaur Name")]
    [Tooltip("Set automatically from the start menu, or type a name here to test.")]
    public string dinoName = "";

    [Header("Fallback Settings")]
    [Tooltip("Use keyword matching on spoken text if Wit.ai returns no intents.")]
    public bool enableTextFallback = true;

    // Call this method from your start menu (e.g., DinoManager) when the player saves a name
    public void SetDinoName(string newName)
    {
        dinoName = newName;
        Debug.Log("Dinosaur name set to: " + dinoName);
    }

    // Called by Wit.ai when a voice or text command receives a response
    public void OnWitResponse(WitResponseNode response)
    {
        if (response == null)
        {
            Debug.Log("Wit.ai: Response was null.");
            return;
        }

        // Log the full raw response from Wit.ai so you can inspect intents and text
        Debug.Log("Wit.ai raw response: " + response.ToString());

        // 1. Get the spoken text from the response
        string spokenText = response["text"]?.Value ?? "";
        string lowerText = spokenText.ToLowerInvariant();

        // 2. Check if the player said the dinosaur's custom name
        if (!string.IsNullOrEmpty(dinoName) &&
            lowerText.Contains(dinoName.ToLowerInvariant()))
        {
            Debug.Log("Dinosaur recognized its name: " + dinoName);
            TriggerWakeAndBark();
            return;
        }

        if (dinoAnimator == null)
        {
            Debug.Log("Wit.ai: dinoAnimator is missing!");
            return;
        }

        // 3. Check standard Wit.ai intents
        string intent = GetFirstIntentName(response);
        Debug.Log("Wit.ai heard intent: '" + intent + "'");

        // 4. Fallback to text matching if Wit.ai returns an empty intents array
        if (string.IsNullOrEmpty(intent) && enableTextFallback)
        {
            intent = InferIntentFromText(lowerText);
            if (!string.IsNullOrEmpty(intent))
            {
                Debug.Log("DinoVoiceCommands: Using text fallback intent '" + intent + "' for text: '" + spokenText + "'");
            }
        }

        if (string.IsNullOrEmpty(intent)) return;

        ExecuteIntent(intent);
    }

    private string GetFirstIntentName(WitResponseNode response)
    {
        WitResponseNode intents = response["intents"];
        if (intents != null && intents.Count > 0)
        {
            return intents[0]?["name"]?.Value ?? "";
        }
        return "";
    }

    private string InferIntentFromText(string lowerText)
    {
        if (string.IsNullOrWhiteSpace(lowerText)) return "";

        if (lowerText.Contains("come here") ||
            lowerText.Contains("follow me") ||
            lowerText.Contains("walk"))
        {
            return "follow_me";
        }

        if (lowerText.Contains("hey buddy") ||
            lowerText.Contains("wake up") ||
            lowerText.Contains("hello") ||
            lowerText.Contains("hi"))
        {
            return "wake_up";
        }

        if (lowerText.Contains("bark") ||
            lowerText.Contains("roar") ||
            lowerText.Contains("speak"))
        {
            return "bark";
        }

        return "";
    }

    private void ExecuteIntent(string intent)
    {
        switch (intent)
        {
            case "bark":
                TriggerWakeAndBark();
                break;

            case "wake_up": // Change to "hey_buddy" if that is the intent name in Wit.ai
                SetBoolIfExists("isSleeping", false);
                break;

            case "follow_me":
                SetBoolIfExists("isSleeping", false);
                SetBoolIfExists("isWalking", true);
                break;
        }
    }

    private void TriggerWakeAndBark()
    {
        SetBoolIfExists("isSleeping", false);

        if (dinoAnimator != null && HasAnimatorParameter(dinoAnimator, "Bark", AnimatorControllerParameterType.Trigger))
        {
            dinoAnimator.SetTrigger("Bark");
        }

        if (dinoAudio != null)
        {
            dinoAudio.Play();
        }
    }

    private void SetBoolIfExists(string paramName, bool value)
    {
        if (dinoAnimator != null && HasAnimatorParameter(dinoAnimator, paramName, AnimatorControllerParameterType.Bool))
        {
            dinoAnimator.SetBool(paramName, value);
        }
    }

    private bool HasAnimatorParameter(Animator animator, string paramName, AnimatorControllerParameterType type)
    {
        if (animator == null) return false;

        foreach (var param in animator.parameters)
        {
            if (param.name == paramName && param.type == type)
            {
                return true;
            }
        }
        return false;
    }

    // Call this from a button or key press to start listening
    public void StartListening()
    {
        if (voiceExperience != null)
        {
            voiceExperience.Activate();
        }
    }
}
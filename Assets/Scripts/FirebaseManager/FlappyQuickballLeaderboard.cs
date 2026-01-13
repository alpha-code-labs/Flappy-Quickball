using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class FlappyQuickballLeaderboard : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField usernameInput;
    public Button submitButton;
    public GameObject leaderboardEntryPrefab;
    public RectTransform leaderboardContent;
    public GameObject leaderboardPanel;
    public GameObject loadingPanel;

    [Header("Firestore Configuration")]
    public string projectId = "flappy-quickball";

    [Header("Layout Settings")]
    public float entryHeight = 60f;
    public float entrySpacing = 10f;

    private string userID;
    private string username;
    private string firestoreBaseUrl;
    private GameManager gameManager;
    public TMP_Text submittedText; // ADD THIS LINE
    void Start()
    {
        userID = SystemInfo.deviceUniqueIdentifier;
        firestoreBaseUrl = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents";

        gameManager = FindObjectOfType<GameManager>();

        if (PlayerPrefs.HasKey("SavedUsername"))
        {
            username = PlayerPrefs.GetString("SavedUsername");
            Debug.Log("✅ Loaded username: " + username);
        }
        else
        {
            username = GenerateRandomUsername();
            PlayerPrefs.SetString("SavedUsername", username);
            PlayerPrefs.Save();
            Debug.Log("🎲 Generated username: " + username);
        }

        usernameInput.text = username;
        Debug.Log("✅ Flappy Quickball Leaderboard is ready");

        // Setup Content Layout Group for proper spacing
        SetupContentLayoutGroup();

        // Submit player info on startup
        SubmitPlayerInfo();
    }

    void SetupContentLayoutGroup()
    {
        // Add Vertical Layout Group to Content if it doesn't exist
        VerticalLayoutGroup layoutGroup = leaderboardContent.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup == null)
        {
            layoutGroup = leaderboardContent.gameObject.AddComponent<VerticalLayoutGroup>();
        }

        // Configure layout settings
        layoutGroup.childAlignment = TextAnchor.UpperCenter;
        layoutGroup.childControlWidth = true;
        layoutGroup.childControlHeight = true;
        layoutGroup.childForceExpandWidth = true;
        layoutGroup.childForceExpandHeight = false;
        layoutGroup.spacing = 15f;
        layoutGroup.padding = new RectOffset(10, 10, 10, 10);

        // Add Content Size Fitter for dynamic sizing
        ContentSizeFitter sizeFitter = leaderboardContent.GetComponent<ContentSizeFitter>();
        if (sizeFitter == null)
        {
            sizeFitter = leaderboardContent.gameObject.AddComponent<ContentSizeFitter>();
        }
        sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        Debug.Log("✅ Content Layout Group configured");
    }

    public void OnSubmitButtonClick()
    {
        Debug.Log("🔄 Submit button clicked");

        string newUsername = usernameInput.text.Trim();
        if (string.IsNullOrEmpty(newUsername))
        {
            Debug.LogWarning("⚠️ Username cannot be empty");
            return;
        }

        // Update username locally
        username = newUsername;
        PlayerPrefs.SetString("SavedUsername", username);
        PlayerPrefs.Save();
        Debug.Log($"✅ Username updated to: {username}");

        // Show "Submitted" text
        if (submittedText != null)
        {
            submittedText.text = "Submitted!";
            submittedText.gameObject.SetActive(true);

            // Hide the text after 2 seconds
            StartCoroutine(HideSubmittedText());
        }

        // ALSO save to Firestore immediately
        string deviceInfo = SystemInfo.deviceModel + " | " + SystemInfo.operatingSystem;
        StartCoroutine(SaveUserInfo(userID, username, deviceInfo));
    }

    // Add this new coroutine to hide the text after a delay:
    private IEnumerator HideSubmittedText()
    {
        yield return new WaitForSeconds(2f); // Show for 2 seconds

        if (submittedText != null)
        {
            submittedText.gameObject.SetActive(false);
        }
    }

    private IEnumerator OptimizedSubmitFlow(string newUsername)
    {
        // Update username immediately
        username = newUsername;
        PlayerPrefs.SetString("SavedUsername", username);
        PlayerPrefs.Save();
        Debug.Log($"🔄 Username updated to: {username}");

        // Get current high score once
        int currentHighScore = gameManager != null ? gameManager.GetHighScore() : PlayerPrefs.GetInt("HighScore", 0);
        string deviceInfo = SystemInfo.deviceModel + " | " + SystemInfo.operatingSystem;

        // Save user info first
        Debug.Log("💾 Saving user info...");
        yield return StartCoroutine(SaveUserInfo(userID, username, deviceInfo));

        // Save high score second  
        Debug.Log("🏀 Saving high score...");
        yield return StartCoroutine(SaveHighScoreWithDetails(userID, username, currentHighScore));

        // Always hide loading and re-enable button
        if (loadingPanel != null)
            loadingPanel.SetActive(false);

        if (submitButton != null)
            submitButton.interactable = true;

        // Show leaderboard
        Debug.Log("✅ Operations completed - showing leaderboard");
        ShowLeaderboardWithFreshData();
    }


    // Callback-based save methods for better error handling
    //private IEnumerator SaveUserInfoWithCallback(string uid, string name, string device, System.Action<bool> callback)
    //{
    //    bool success = false;

    //    try
    //    {
    //        yield return StartCoroutine(SaveUserInfo(uid, name, device));
    //        success = true;
    //    }
    //    catch (System.Exception e)
    //    {
    //        Debug.LogError($"❌ SaveUserInfo failed: {e.Message}");
    //    }

    //    callback?.Invoke(success);
    //}

    //private IEnumerator SaveHighScoreWithCallback(string uid, string name, int score, System.Action<bool> callback)
    //{
    //    bool success = false;

    //    try
    //    {
    //        yield return StartCoroutine(SaveHighScoreWithDetails(uid, name, score));
    //        success = true;
    //    }
    //    catch (System.Exception e)
    //    {
    //        Debug.LogError($"❌ SaveHighScore failed: {e.Message}");
    //    }

    //    callback?.Invoke(success);
    //}


    private void SaveUserInfoWithCallback(string uid, string name, string device, System.Action<bool> callback)
    {
        // Start the coroutine and handle the callback when it's done
        StartCoroutine(SaveUserInfoCoroutine(uid, name, device, callback));
    }

    private IEnumerator SaveUserInfoCoroutine(string uid, string name, string device, System.Action<bool> callback)
    {
        bool success = false;

        // No try-catch around yield return
        yield return StartCoroutine(SaveUserInfo(uid, name, device));
        success = true; // If we get here, it succeeded

        // Handle any errors in the SaveUserInfo method itself
        callback?.Invoke(success);
    }

    // Optimized leaderboard display method
    private void ShowLeaderboardWithFreshData()
    {
        // Show leaderboard panel immediately
        leaderboardPanel.SetActive(true);

        // Clear existing data
        ClearLeaderboard();

        // Load fresh data asynchronously
        StartCoroutine(LoadLeaderboardWithoutLoading());
    }

    private IEnumerator LoadLeaderboardWithoutLoading()
    {
        // Create header first for immediate visual feedback
        CreateLeaderboardHeader();

        // Load data in background
        yield return StartCoroutine(LoadLeaderboardCoroutine());

        Debug.Log("✅ Leaderboard refreshed with updated username");
    }

    // FIXED: Single SaveUserInfo method with proper error handling
    IEnumerator SaveUserInfo(string uid, string name, string device)
    {
        string url = $"{firestoreBaseUrl}/users/{uid}";

        string jsonData = $@"{{
            ""fields"": {{
                ""userName"": {{
                    ""stringValue"": ""{name}""
                }},
                ""deviceInfo"": {{
                    ""stringValue"": ""{device}""
                }}
            }}
        }}";

        using (UnityWebRequest request = new UnityWebRequest(url, "PATCH"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 10; // Add timeout

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"✅ Saved user info for {uid} with name {name}");
            }
            else
            {
                Debug.LogError($"❌ Failed to save user info: {request.error}");
                throw new System.Exception($"Failed to save user info: {request.error}");
            }
        }
    }

    IEnumerator SaveHighScoreWithDetails(string uid, string name, int score)
    {
        Debug.Log($"🌐 SaveHighScoreWithDetails called: {name} - {score}");

        string url = $"{firestoreBaseUrl}/flappy_quickball_leaderboard/{uid}";
        Debug.Log($"🌐 Firestore URL: {url}");

        string jsonData = $@"{{
            ""fields"": {{
                ""uid"": {{
                    ""stringValue"": ""{uid}""
                }},
                ""userName"": {{
                    ""stringValue"": ""{name}""
                }},
                ""highScore"": {{
                    ""integerValue"": {score}
                }},
                ""lastUpdated"": {{
                    ""timestampValue"": ""{System.DateTime.UtcNow:yyyy-MM-ddTHH:mm:ssZ}""
                }}
            }}
        }}";

        using (UnityWebRequest request = new UnityWebRequest(url, "PATCH"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.timeout = 10; // Add timeout

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"✅ SUCCESS: High score {score} uploaded for {name} ({uid})");
            }
            else
            {
                Debug.LogError($"❌ FAILED to upload high score: {request.error}");
                Debug.LogError($"❌ Response: {request.downloadHandler.text}");
                throw new System.Exception($"Failed to save high score: {request.error}");
            }
        }
    }

    // Startup player info submission - simplified
    void SubmitPlayerInfo()
    {
        string currentUsername = PlayerPrefs.GetString("SavedUsername", username);
        string deviceInfo = SystemInfo.deviceModel + " | " + SystemInfo.operatingSystem;
        int currentHighScore = gameManager != null ? gameManager.GetHighScore() : PlayerPrefs.GetInt("HighScore", 0);

        Debug.Log($"🏀 Auto-submitting high score: {currentHighScore} for {currentUsername}");

        // Save user info and high score on startup
        StartCoroutine(SaveUserInfo(userID, currentUsername, deviceInfo));

        if (currentHighScore >= 0)
        {
            StartCoroutine(SaveHighScoreWithDetails(userID, currentUsername, currentHighScore));
        }
    }

    // Add application pause handling to prevent issues when screen closes
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            Debug.Log("🔄 Application paused - stopping network operations");
            StopAllCoroutines();

            // Hide loading panel if visible
            if (loadingPanel != null && loadingPanel.activeInHierarchy)
            {
                loadingPanel.SetActive(false);
            }

            // Re-enable submit button
            if (submitButton != null)
            {
                submitButton.interactable = true;
            }
        }
        else
        {
            Debug.Log("🔄 Application resumed");
        }
    }

    // Add application focus handling
    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            Debug.Log("🔄 Application lost focus");
            // Save current state to PlayerPrefs as backup
            if (!string.IsNullOrEmpty(username))
            {
                PlayerPrefs.SetString("SavedUsername", username);
                PlayerPrefs.Save();
            }
        }
    }

    public void LoadLeaderboard()
    {
        Debug.Log("🎯 LoadLeaderboard called");
        ClearLeaderboard();
        StartCoroutine(LoadLeaderboardCoroutine());
    }

    IEnumerator LoadLeaderboardCoroutine()
    {
        string url = $"{firestoreBaseUrl}/flappy_quickball_leaderboard?pageSize=50";
        Debug.Log($"🌐 Loading leaderboard from: {url}");

        using (UnityWebRequest request = new UnityWebRequest(url, "GET"))
        {
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("User-Agent", "Unity3D");
            request.timeout = 30;

            Debug.Log("📡 Sending GET request...");
            yield return request.SendWebRequest();

            Debug.Log($"🌐 Load Request completed");
            Debug.Log($"🌐 Load Result: {request.result}");
            Debug.Log($"🌐 Load Response Code: {request.responseCode}");

            if (request.result != UnityWebRequest.Result.Success)
            {
                if (loadingPanel != null) loadingPanel.SetActive(false);
                Debug.LogError($"❌ Failed to load leaderboard: {request.error}");
                Debug.LogError($"❌ Load Response: {request.downloadHandler.text}");
                yield break;
            }

            List<(string uid, string name, int score)> results = null;

            try
            {
                string jsonResponse = request.downloadHandler.text;
                Debug.Log($"📄 JSON Response length: {jsonResponse.Length}");
                results = ParseLeaderboardResponseWithNames(jsonResponse);

                if (results.Count == 0)
                {
                    Debug.LogWarning("⚠️ No leaderboard entries found");
                    if (loadingPanel != null) loadingPanel.SetActive(false);
                    yield break;
                }

                // Sort by high score descending
                results.Sort((a, b) => b.score.CompareTo(a.score));
                Debug.Log($"✅ Sorted {results.Count} leaderboard entries");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ Failed to parse leaderboard: {e.Message}");
                if (loadingPanel != null) loadingPanel.SetActive(false);
                yield break;
            }

            // CREATE HEADER FIRST
            CreateLeaderboardHeader();

            // Populate leaderboard UI
            if (results != null && results.Count > 0)
            {
                yield return StartCoroutine(PopulateLeaderboard(results));
            }
        }
    }

    List<(string uid, string name, int score)> ParseLeaderboardResponseWithNames(string jsonResponse)
    {
        List<(string uid, string name, int score)> results = new List<(string, string, int)>();

        try
        {
            if (!jsonResponse.Contains("\"documents\""))
            {
                Debug.LogWarning("⚠️ No documents found in response");
                return results;
            }

            int documentsStart = jsonResponse.IndexOf("\"documents\":");
            int arrayStart = jsonResponse.IndexOf("[", documentsStart);
            int arrayEnd = jsonResponse.LastIndexOf("]");

            if (arrayStart == -1 || arrayEnd == -1) return results;

            string documentsContent = jsonResponse.Substring(arrayStart + 1, arrayEnd - arrayStart - 1).Trim();
            if (string.IsNullOrEmpty(documentsContent)) return results;

            // Parse documents
            List<string> documentStrings = new List<string>();
            int braceCount = 0;
            int docStart = 0;

            for (int i = 0; i < documentsContent.Length; i++)
            {
                if (documentsContent[i] == '{')
                {
                    if (braceCount == 0) docStart = i;
                    braceCount++;
                }
                else if (documentsContent[i] == '}')
                {
                    braceCount--;
                    if (braceCount == 0)
                    {
                        string doc = documentsContent.Substring(docStart, i - docStart + 1);
                        documentStrings.Add(doc);
                    }
                }
            }

            foreach (string docString in documentStrings)
            {
                string uid = "";
                string name = "";
                int score = 0;

                // Extract UID
                int uidIndex = docString.IndexOf("\"uid\"");
                if (uidIndex != -1)
                {
                    int stringValueIndex = docString.IndexOf("\"stringValue\"", uidIndex);
                    if (stringValueIndex != -1)
                    {
                        int valueStart = docString.IndexOf("\"", stringValueIndex + 13) + 1;
                        int valueEnd = docString.IndexOf("\"", valueStart);
                        if (valueStart > 0 && valueEnd > valueStart)
                        {
                            uid = docString.Substring(valueStart, valueEnd - valueStart);
                        }
                    }
                }

                // Extract userName
                int nameIndex = docString.IndexOf("\"userName\"");
                if (nameIndex != -1)
                {
                    int stringValueIndex = docString.IndexOf("\"stringValue\"", nameIndex);
                    if (stringValueIndex != -1)
                    {
                        int valueStart = docString.IndexOf("\"", stringValueIndex + 13) + 1;
                        int valueEnd = docString.IndexOf("\"", valueStart);
                        if (valueStart > 0 && valueEnd > valueStart)
                        {
                            name = docString.Substring(valueStart, valueEnd - valueStart);
                        }
                    }
                }

                // Extract high score
                int scoreIndex = docString.IndexOf("\"highScore\"");
                if (scoreIndex != -1)
                {
                    int intValueIndex = docString.IndexOf("\"integerValue\"", scoreIndex);
                    if (intValueIndex != -1)
                    {
                        int colonIndex = docString.IndexOf(":", intValueIndex + 14);
                        if (colonIndex != -1)
                        {
                            int valueStart = colonIndex + 1;
                            while (valueStart < docString.Length &&
                                   (char.IsWhiteSpace(docString[valueStart]) || docString[valueStart] == '"'))
                            {
                                valueStart++;
                            }

                            int valueEnd = valueStart;
                            while (valueEnd < docString.Length &&
                                   (char.IsDigit(docString[valueEnd]) ||
                                    (valueEnd == valueStart && docString[valueEnd] == '-')))
                            {
                                valueEnd++;
                            }

                            if (valueEnd > valueStart)
                            {
                                string scoreStr = docString.Substring(valueStart, valueEnd - valueStart);
                                int.TryParse(scoreStr, out score);
                            }
                        }
                    }
                }

                if (!string.IsNullOrEmpty(uid) && score >= 0)
                {
                    if (string.IsNullOrEmpty(name))
                        name = "Guest";

                    results.Add((uid, name, score));
                    Debug.Log($"✅ Parsed entry: {name} - {score}");
                }
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Error parsing leaderboard: {e.Message}");
        }

        Debug.Log($"📊 Total parsed entries: {results.Count}");
        return results;
    }

    private IEnumerator PopulateLeaderboard(List<(string uid, string name, int score)> sortedResults)
    {
        Debug.Log($"🎯 PopulateLeaderboard called with {sortedResults.Count} results");

        for (int i = 0; i < sortedResults.Count; i++)
        {
            var (uid, name, score) = sortedResults[i];
            int rank = i + 1;

            // Create entry panel
            GameObject entryPanel = Instantiate(leaderboardEntryPrefab, leaderboardContent);
            entryPanel.SetActive(true);

            // Set proper height
            LayoutElement layoutElement = entryPanel.GetComponent<LayoutElement>();
            if (layoutElement == null)
            {
                layoutElement = entryPanel.AddComponent<LayoutElement>();
            }

            layoutElement.preferredHeight = 100f;
            layoutElement.minHeight = 100f;
            layoutElement.flexibleHeight = 0f;

            // Force the RectTransform height as well
            RectTransform entryRect = entryPanel.GetComponent<RectTransform>();
            if (entryRect != null)
            {
                entryRect.sizeDelta = new Vector2(entryRect.sizeDelta.x, 100f);
            }

            Debug.Log($"✅ Entry {rank} created with height: {layoutElement.preferredHeight}");

            // Find text components
            TMP_Text[] tmpTexts = entryPanel.GetComponentsInChildren<TMP_Text>(true);
            UnityEngine.UI.Text[] legacyTexts = entryPanel.GetComponentsInChildren<UnityEngine.UI.Text>(true);

            Debug.Log($"🔍 Found {tmpTexts.Length} TMP_Text and {legacyTexts.Length} legacy Text components");

            // Set text data
            if (tmpTexts.Length >= 3)
            {
                tmpTexts[0].text = rank.ToString();
                tmpTexts[1].text = name;
                tmpTexts[2].text = score.ToString();

                Debug.Log($"🏀 Entry {rank}: {name} - {score} (TMP_Text)");
            }
            else if (legacyTexts.Length >= 3)
            {
                legacyTexts[0].text = rank.ToString();
                legacyTexts[1].text = name;
                legacyTexts[2].text = score.ToString();

                Debug.Log($"🏀 Entry {rank}: {name} - {score} (Legacy Text)");
            }
            else
            {
                Debug.LogWarning($"⚠️ Not enough text components found for entry {rank}");
            }

            yield return new WaitForSeconds(0.02f); // Reduced delay
        }

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }

        Debug.Log("🎯 PopulateLeaderboard completed");
    }

    void CreateLeaderboardHeader()
    {
        // Check if header already exists
        Transform existingHeader = leaderboardContent.Find("LeaderboardHeader");
        if (existingHeader != null)
        {
            return; // Header already exists
        }

        // Create header using the same prefab
        GameObject headerPanel = Instantiate(leaderboardEntryPrefab, leaderboardContent);
        headerPanel.name = "LeaderboardHeader";
        headerPanel.SetActive(true);

        // Set it as first child (top of the list)
        headerPanel.transform.SetSiblingIndex(0);

        // Set proper height
        LayoutElement layoutElement = headerPanel.GetComponent<LayoutElement>();
        if (layoutElement == null)
        {
            layoutElement = headerPanel.AddComponent<LayoutElement>();
        }

        layoutElement.preferredHeight = 80f;
        layoutElement.minHeight = 80f;
        layoutElement.flexibleHeight = 0f;

        // Find text components and set header text
        TMP_Text[] tmpTexts = headerPanel.GetComponentsInChildren<TMP_Text>(true);
        UnityEngine.UI.Text[] legacyTexts = headerPanel.GetComponentsInChildren<UnityEngine.UI.Text>(true);

        if (tmpTexts.Length >= 3)
        {
            tmpTexts[0].text = "Rank";
            tmpTexts[1].text = "Name";
            tmpTexts[2].text = "Highscore";
        }
        else if (legacyTexts.Length >= 3)
        {
            legacyTexts[0].text = "Rank";
            legacyTexts[1].text = "Name";
            legacyTexts[2].text = "Highscore";
        }

        // Change background color to make it look like a header
        Image panelBg = headerPanel.GetComponent<Image>();
        if (panelBg != null)
        {
            panelBg.color = new Color(141f / 255f, 178f / 255f, 8f / 255f, 1f); // #8DB208
        }

        Debug.Log("✅ Leaderboard header created");
    }

    public void ClearLeaderboard()
    {
        foreach (Transform child in leaderboardContent)
        {
            // Don't destroy the prefab or the header
            if (child != leaderboardEntryPrefab.transform && child.name != "LeaderboardHeader")
            {
                Destroy(child.gameObject);
            }
        }
    }

    string GenerateRandomUsername()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var rand = new System.Random();
        char[] stringChars = new char[4];
        for (int i = 0; i < stringChars.Length; i++)
            stringChars[i] = chars[rand.Next(chars.Length)];
        return "Player_" + new string(stringChars);
    }

    public void OnNewHighScore()
    {
        Debug.Log("🎯 OnNewHighScore() called");

        if (gameManager != null)
        {
            int newHighScore = gameManager.highScore;
            int playerPrefsScore = PlayerPrefs.GetInt("HighScore", -1);
            string currentUsername = PlayerPrefs.GetString("SavedUsername", username);

            Debug.Log($"🏀 GameManager High Score: {newHighScore}");
            Debug.Log($"🏀 PlayerPrefs High Score: {playerPrefsScore}");
            Debug.Log($"🏀 Username: {currentUsername}");

            int scoreToSave = Mathf.Max(newHighScore, playerPrefsScore);

            if (scoreToSave > 0)
            {
                Debug.Log($"📤 Saving score {scoreToSave} for {currentUsername} to Firestore...");
                StartCoroutine(SaveHighScoreWithDetails(userID, currentUsername, scoreToSave));
                username = currentUsername;
            }
            else
            {
                Debug.LogWarning("⚠️ Score is 0 or negative, not saving to backend");
            }
        }
        else
        {
            Debug.LogError("❌ GameManager is null in OnNewHighScore!");

            int fallbackScore = PlayerPrefs.GetInt("HighScore", 0);
            string fallbackUsername = PlayerPrefs.GetString("SavedUsername", username);

            if (fallbackScore > 0)
            {
                Debug.Log($"🔄 Fallback: Saving {fallbackScore} for {fallbackUsername}");
                StartCoroutine(SaveHighScoreWithDetails(userID, fallbackUsername, fallbackScore));
            }
        }
    }

    public void OnGameOver(int finalScore)
    {
        if (gameManager != null)
        {
            int currentHighScore = gameManager.highScore;
            string currentUsername = PlayerPrefs.GetString("SavedUsername", username);

            Debug.Log($"🎮 Game Over - Final Score: {finalScore}, Current High Score: {currentHighScore}");

            if (finalScore >= currentHighScore)
            {
                Debug.Log($"🏆 Final score qualifies as high score! Saving...");
                StartCoroutine(SaveHighScoreWithDetails(userID, currentUsername, finalScore));
            }
            else
            {
                Debug.Log($"📊 Final score doesn't beat high score. Not saving.");
            }
        }
    }

    public void ForceSaveCurrentHighScore()
    {
        if (gameManager != null)
        {
            int currentHighScore = gameManager.highScore;
            string currentUsername = PlayerPrefs.GetString("SavedUsername", username);

            Debug.Log($"🔄 FORCE SAVING: {currentUsername} - {currentHighScore}");
            StartCoroutine(SaveHighScoreWithDetails(userID, currentUsername, currentHighScore));
        }
        else
        {
            int savedHighScore = PlayerPrefs.GetInt("HighScore", 0);
            string savedUsername = PlayerPrefs.GetString("SavedUsername", username);

            Debug.Log($"🔄 FORCE SAVING (from PlayerPrefs): {savedUsername} - {savedHighScore}");
            StartCoroutine(SaveHighScoreWithDetails(userID, savedUsername, savedHighScore));
        }
    }

    public void SaveHighScoreWithCurrentUsername(int score)
    {
        string currentUsername = PlayerPrefs.GetString("SavedUsername", username);

        Debug.Log($"💾 SaveHighScoreWithCurrentUsername: {currentUsername} - {score}");

        username = currentUsername;

        if (usernameInput != null)
        {
            usernameInput.text = currentUsername;
        }

        StartCoroutine(SaveHighScoreWithDetails(userID, currentUsername, score));

        Debug.Log($"✅ High score save initiated with current username: {currentUsername} - {score}");
    }

    public void ShowLeaderboard()
    {
        leaderboardPanel.SetActive(true);
        LoadLeaderboard();
    }

    public void HideLeaderboard()
    {
        leaderboardPanel.SetActive(false);
    }

    [ContextMenu("Test Save Specific Score")]
    public void TestSaveSpecificScore()
    {
        Debug.Log("🧪 Testing save with specific score...");

        int testScore = 9;
        string testUsername = "Player_G";

        Debug.Log($"🧪 Test saving: {testUsername} - {testScore}");
        StartCoroutine(SaveHighScoreWithDetails(userID, testUsername, testScore));
    }

    [ContextMenu("Test Complete Username Change Flow")]
    public void TestCompleteFlow()
    {
        Debug.Log("🧪 Testing complete username change flow...");

        string testUsername = "TestPlayer_" + UnityEngine.Random.Range(1000, 9999);
        usernameInput.text = testUsername;

        Debug.Log($"🧪 Changed username to: {testUsername}");

        OnSubmitButtonClick();
    }
}
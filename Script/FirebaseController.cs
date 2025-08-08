using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Firestore;
using System;
using System.IO;
using System.Threading.Tasks;

public class FirebaseController : MonoBehaviour
{
    // UI Elements
    [SerializeField] private GameObject loginPanel, registerPanel, homePanel, MainmenuPanel, ErrorPanel; // References to UI panels
    [SerializeField] private TMP_InputField loginEmail, loginPassword, signupName, signupEmail, signupPassword, signupConfirmPassword; // Input fields for login and registration
    [SerializeField] private TMP_Text nameProfile; // Text to display the user's profile name
    [SerializeField] private TMP_Text error; // Text to display error messages

    Firebase.Auth.FirebaseAuth auth; // Firebase authentication instance
    Firebase.Auth.FirebaseUser user; // Current authenticated user
    [SerializeField] private FirebaseFirestore db; // Firebase Firestore instance

    bool isSignIn = false; // Flag to check if the user is signed in

    void Start()
    {
        // Check and fix Firebase dependencies
        Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var dependencyStatus = task.Result;
            if (dependencyStatus == Firebase.DependencyStatus.Available)
            {
                // Initialize Firebase if dependencies are available
                InitializeFirebase();
            }
            else
            {
                // Log error if dependencies are not resolved
                UnityEngine.Debug.LogError(System.String.Format("Could not resolve all Firebase dependencies: {0}", dependencyStatus));
            }
        });

        OpenHomePanel(); // Open the home panel by default
    }

    void InitializeFirebase()
    {
        auth = FirebaseAuth.DefaultInstance; // Get the Firebase Auth instance
        db = FirebaseFirestore.DefaultInstance; // Get the Firebase Firestore instance
        auth.StateChanged += AuthStateChanged; // Subscribe to auth state changes
        AuthStateChanged(this, null); // Initialize auth state
    }

    // Method to open the login panel
    public void OpenLogInPanel()
    {
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
        homePanel.SetActive(false);
        MainmenuPanel.SetActive(false);
        ErrorPanel.SetActive(false);
    }

    // Method to open the registration panel
    public void OpenRegisterPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
        homePanel.SetActive(false);
        MainmenuPanel.SetActive(false);
        ErrorPanel.SetActive(false);
    }

    // Method to open the home panel
    public void OpenHomePanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        homePanel.SetActive(true);
        MainmenuPanel.SetActive(false);
        ErrorPanel.SetActive(false);
    }

    // Method to open the main menu panel
    public void OpenMainMenuPanel()
    {
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
        homePanel.SetActive(false);
        MainmenuPanel.SetActive(true);
        ErrorPanel.SetActive(false);

        GetUserFromFirestore();
    }

    /* public void OpenMainPanel(GameObject panel)
     {
         // Deactivate all panels
         loginPanel.SetActive(false);
         registerPanel.SetActive(false);
         homePanel.SetActive(false);
         MainmenuPanel.SetActive(true);

        // GetUserFromFirestore();

     }*/

    // Method to retrieve user data from Firestore and set the username text
    void GetUserFromFirestore()
    {
        FirebaseFirestore db = FirebaseFirestore.DefaultInstance;
        Firebase.Auth.FirebaseUser currentUser = auth.CurrentUser;

        if (currentUser != null)
        {
            string userId = currentUser.UserId;

            CollectionReference usersCollection = db.Collection("users");
            DocumentReference userDocRef = usersCollection.Document(userId);

            userDocRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted || task.IsCanceled)
                {
                    Debug.LogError("Failed to fetch user data from Firestore: " + task.Exception);
                }
                else
                {
                    DocumentSnapshot snapshot = task.Result;
                    if (snapshot.Exists)
                    {
                        Dictionary<string, object> userData = snapshot.ToDictionary();
                        DisplayUserProfile(userData);
                    }
                    else
                    {
                        Debug.LogError("User document does not exist in Firestore.");
                    }
                }
            });
        }
    }

    void DisplayUserProfile(Dictionary<string, object> userData)
    {
        if (userData.ContainsKey("username"))
        {
            FirebaseFirestore db = FirebaseFirestore.DefaultInstance;
            Firebase.Auth.FirebaseUser currentUser = auth.CurrentUser;

            string name = userData["username"].ToString();

            // Display the retrieved data in the profile panel
            nameProfile.text = name;
            Debug.Log("Username: " + name);

        }
        else
        {
            Debug.LogError("User data in Firestore is incomplete.");
        }
    }

    // Method to handle login button click
    public void Login()
    {
        if (string.IsNullOrEmpty(loginEmail.text) && string.IsNullOrEmpty(loginPassword.text))
        {
            showNotificationMessage("Sila masukkan semua maklumat"); // Display error if fields are empty
            return;
        }

        // Sign in user with email and password
        SignInUser(loginEmail.text, loginPassword.text);
    }

    // Method to handle registration button click
    public void RegisterUser()
    {
        if (string.IsNullOrEmpty(signupEmail.text) && string.IsNullOrEmpty(signupPassword.text) && string.IsNullOrEmpty(signupConfirmPassword.text) && string.IsNullOrEmpty(signupName.text))
        {
            showNotificationMessage("Sila masukkan semua maklumat"); // Display error if fields are empty
            return;
        }

        // Create a new user with email and password
        CreateUser(signupEmail.text, signupPassword.text, signupName.text);
    }

    // Method to handle logout button click
    public void LogOut()
    {
        auth.SignOut(); // Sign out the user
        OpenHomePanel(); // Open the home panel
    }

    // Method to create a new user
    public void CreateUser(string email, string password, string name)
    {
        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync was canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("CreateUserWithEmailAndPasswordAsync encountered an error: " + task.Exception);
                foreach (Exception exception in task.Exception.Flatten().InnerExceptions)
                {
                    Firebase.FirebaseException firebaseEx = exception as Firebase.FirebaseException;
                    if (firebaseEx != null)
                    {
                        var errorCode = (AuthError)firebaseEx.ErrorCode;
                        showNotificationMessage(GetErrorMessage(errorCode)); // Display error message
                    }
                }
                return;
            }

            Firebase.Auth.FirebaseUser newUser = task.Result.User;
            Debug.LogFormat("User signed in successfully: {0} ({1})", newUser.DisplayName, newUser.UserId);
            UpdateUserProfile(name); // Update user profile with the name

            OpenLogInPanel(); // Open the login panel
            showNotificationMessage("Akaun Berjaya Didaftarkan"); // Show success notification
        });
    }

    // Method to sign in an existing user
    public void SignInUser(string email, string password)
    {
        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("SignInWithEmailAndPasswordAsync was canceled.");
                foreach (Exception exception in task.Exception.Flatten().InnerExceptions)
                {
                    Firebase.FirebaseException firebaseEx = exception as Firebase.FirebaseException;
                    if (firebaseEx != null)
                    {
                        var errorCode = (AuthError)firebaseEx.ErrorCode;
                        showNotificationMessage(GetErrorMessage(errorCode));
                    }
                }
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("SignInWithEmailAndPasswordAsync encountered an error: " + task.Exception);
                foreach (Exception exception in task.Exception.Flatten().InnerExceptions)
                {
                    Firebase.FirebaseException firebaseEx = exception as Firebase.FirebaseException;
                    if (firebaseEx != null)
                    {
                        var errorCode = (AuthError)firebaseEx.ErrorCode;
                        showNotificationMessage(GetErrorMessage(errorCode));
                    }
                }
                return;
            }

            Firebase.Auth.AuthResult result = task.Result;
            Debug.LogFormat("User signed in successfully: {0} ({1})", result.User.DisplayName, result.User.UserId);

            OpenMainMenuPanel();
        });
    }

    // Method to handle auth state changes
    public void AuthStateChanged(object sender, System.EventArgs eventArgs)
    {
        if (auth.CurrentUser != user)
        {
            bool signedIn = user != auth.CurrentUser && auth.CurrentUser != null && auth.CurrentUser.IsValid();
            if (!signedIn && user != null)
            {
                Debug.Log("Signed out " + user.UserId);
            }
            user = auth.CurrentUser;
            if (signedIn)
            {
                Debug.Log("Signed in " + user.UserId);
                isSignIn = true; // Set flag to true when user is signed in
            }
        }
    }

    void OnDestroy()
    {
        auth.StateChanged -= AuthStateChanged; // Unsubscribe from auth state changes
        auth = null;
    }

    // Method to update user profile
    void UpdateUserProfile(string UserName)
    {
        Firebase.Auth.FirebaseUser user = auth.CurrentUser;
        if (user != null)
        {
            Firebase.Auth.UserProfile profile = new Firebase.Auth.UserProfile
            {
                DisplayName = UserName,
                PhotoUrl = new System.Uri("https://via.placeholder.com/150C/O%20https://placeholder.com/"), // Placeholder URL for profile photo
            };
            user.UpdateUserProfileAsync(profile).ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("UpdateUserProfileAsync was canceled.");
                    return;
                }
                if (task.IsFaulted)
                {
                    Debug.LogError("UpdateUserProfileAsync encountered an error: " + task.Exception);
                    return;
                }

                SaveUsernameToFirestore(user.UserId, UserName); // Save username to Firestore

                Debug.Log("User profile updated successfully.");
                showNotificationMessage("Akaun Berjaya Didaftarkan"); // Show success notification
            });
        }
    }

    // Method to save username to Firestore
    void SaveUsernameToFirestore(string userId, string username)
    {
        Dictionary<string, object> userDoc = new Dictionary<string, object>
        {
            { "username", username } // Create a dictionary with the username
        };

        db.Collection("users").Document(userId).SetAsync(userDoc).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                Debug.LogError("Failed to save username to Firestore: " + task.Exception);
                return;
            }

            Debug.Log("Username saved to Firestore successfully.");
        });
    }

    bool isSinged = false; // Flag to check if the user is signed
    void Update()
    {
        if (isSignIn)
        {
            if (!isSinged)
            {
                isSinged = true;
                nameProfile.text = user.DisplayName; // Update profile name
                OpenMainMenuPanel(); // Open the main menu panel
            }
        }
    }

    private void showNotificationMessage(string message)
    {
        error.text = "" + message;

        ErrorPanel.SetActive(true);
        StartCoroutine(HideErrorPanelAfterDelay(3f)); // Hide after 3 seconds
    }

    // Coroutine to hide the error panel after a delay
    private IEnumerator HideErrorPanelAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ErrorPanel.SetActive(false);
    }

    // Method to get error messages based on auth error codes
    private static string GetErrorMessage(AuthError errorCode)
    {
        var message = "";
        switch (errorCode)
        {
            case AuthError.AccountExistsWithDifferentCredentials:
                message = "Akaun Telah Wujud";
                break;
            case AuthError.MissingPassword:
                message = "Tiada Kata Laluan";
                break;
            case AuthError.WeakPassword:
                message = "Kata Laluan Lemah";
                break;
            case AuthError.WrongPassword:
                message = "Kata Laluan Tidak Tepat";
                break; // Display error message here
            case AuthError.EmailAlreadyInUse:
                message = "Emel Telah Digunakan";
                break;
            case AuthError.InvalidEmail:
                message = "Emel Tidak Sah";
                break;
            case AuthError.MissingEmail:
                message = "Tiada Emel";
                break;
            default:
                message = "Ralat";
                break;
        }
        return message;
    }
}

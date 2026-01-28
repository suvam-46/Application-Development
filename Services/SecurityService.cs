using Microsoft.Maui.Storage;

namespace JournalApp.Services
{
    public class SecurityService
    {
        // The unique key used to store the PIN in the device's preferences
        private const string PinKey = "user_journal_security_pin";

        /// <summary>
        /// Checks if the user has already established a security PIN.
        /// </summary>
        public bool IsPinSet()
        {
            return !string.IsNullOrEmpty(GetPin());
        }

        /// <summary>
        /// Retrieves the stored PIN from the device storage.
        /// </summary>
        public string GetPin()
        {
            return Preferences.Default.Get(PinKey, string.Empty);
        }

        /// <summary>
        /// Saves a new PIN to the device storage.
        /// </summary>
        public void SetPin(string pin)
        {
            Preferences.Default.Set(PinKey, pin);
        }

        /// <summary>
        /// Removes the PIN from the device, effectively disabling security.
        /// </summary>
        public void ClearPin()
        {
            Preferences.Default.Remove(PinKey);
        }

        /// <summary>
        /// Validates if the provided input matches the saved PIN.
        /// </summary>
        public bool VerifyPin(string inputPin)
        {
            var savedPin = GetPin();
            
            // Return true only if a PIN exists and matches the input exactly
            if (string.IsNullOrEmpty(savedPin)) return false;
            
            return savedPin == inputPin;
        }
    }
}
namespace finance.Services
{
    public class AuthenticationService
    {
        private bool _isAuthenticated = false;

        public event Action? OnStateChanged;

        public bool IsAuthenticated => _isAuthenticated;

        public void Login()
        {
            _isAuthenticated = true;
            NotifyStateChanged();
        }

        public void Logout()
        {
            _isAuthenticated = false;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}

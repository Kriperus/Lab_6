using System;

namespace OopTask
{
    public class UserAccess
    {
        private bool _hasAdminRights;
        private bool _isAccountActive;

        public bool HasAdminRights
        {
            get
            {
                return _hasAdminRights;
            }
            set
            {
                _hasAdminRights = value;
            }
        }

        public bool IsAccountActive
        {
            get
            {
                return _isAccountActive;
            }
            set
            {
                _isAccountActive = value;
            }
        }

        public UserAccess()
        {
            _hasAdminRights = false;
            _isAccountActive = false;
        }

        public UserAccess(bool hasAdminRights, bool isAccountActive)
        {
            _hasAdminRights = hasAdminRights;
            _isAccountActive = isAccountActive;
        }

        public UserAccess(UserAccess other)
        {
            if (other != null)
            {
                _hasAdminRights = other._hasAdminRights;
                _isAccountActive = other._isAccountActive;
            }
            else
            {
                _hasAdminRights = false;
                _isAccountActive = false;
            }
        }

        public string GetNegation()
        {
            bool negAdmin = !_hasAdminRights;
            bool negActive = !_isAccountActive;

            return $"Отрицания полей: HasAdminRights = {negAdmin}, IsAccountActive = {negActive}";
        }

        public virtual bool HasFullAccess()
        {
            return _hasAdminRights && _isAccountActive;
        }

        public override string ToString()
        {
            return $"Права администратора: {_hasAdminRights}, Аккаунт активен: {_isAccountActive}";
        }
    }
}
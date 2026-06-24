using System;

namespace OopTask
{
    public class SecureUserAccess : UserAccess
    {
        private bool _isTwoFactorEnabled;

        public bool IsTwoFactorEnabled
        {
            get
            {
                return _isTwoFactorEnabled;
            }
            set
            {
                _isTwoFactorEnabled = value;
            }
        }

        public SecureUserAccess()
            : base()
        {
            _isTwoFactorEnabled = false;
        }

        public SecureUserAccess(bool hasAdminRights, bool isAccountActive, bool isTwoFactorEnabled)
            : base(hasAdminRights, isAccountActive)
        {
            _isTwoFactorEnabled = isTwoFactorEnabled;
        }

        public SecureUserAccess(SecureUserAccess other)
            : base(other)
        {
            if (other != null)
            {
                _isTwoFactorEnabled = other._isTwoFactorEnabled;
            }
            else
            {
                _isTwoFactorEnabled = false;
            }
        }

        public bool CanEnableTwoFactor()
        {
            return IsAccountActive;
        }

        public string GetSecurityStatus()
        {
            if (!IsAccountActive)
            {
                return "Учётная запись неактивна. Доступ запрещён.";
            }

            if (!HasAdminRights)
            {
                return "Нет прав администратора. Доступ ограничен.";
            }

            if (!_isTwoFactorEnabled)
            {
                return "Двухфакторная аутентификация отключена. Требуется настройка.";
            }

            return "Полный защищённый доступ разрешён.";
        }

        public bool ToggleTwoFactor()
        {
            if (IsAccountActive)
            {
                _isTwoFactorEnabled = !_isTwoFactorEnabled;
                Console.WriteLine("Двухфакторная аутентификация успешно переключена.");

                return true;
            }
            else
            {
                Console.WriteLine("Ошибка: Нельзя изменить настройки безопасности неактивного аккаунта.");

                return false;
            }
        }

        public override bool HasFullAccess()
        {
            return HasAdminRights && IsAccountActive && _isTwoFactorEnabled;
        }

        public override string ToString()
        {
            return $"{base.ToString()}, Двухфакторная аутентификация: {_isTwoFactorEnabled}";
        }
    }
}
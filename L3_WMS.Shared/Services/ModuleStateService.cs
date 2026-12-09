using System;

namespace L3_WMS.Shared.Services
{
    public class ModuleStateService
    {
        public event Action? OnStateChanged;

        private string _title = "Administración de Usuarios";
        private string _description = "Modulo de creación de usuarios del sistema internos y externos para el accesso a la aplicación";
        private string _iconClassName = "title_image_users";

        public string Title
        {
            get => _title;
            set
            {
                if (_title != value)
                {
                    _title = value;
                    NotifyStateChanged();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    NotifyStateChanged();
                }
            }
        }

        public string IconClassName
        {
            get => _iconClassName;
            set
            {
                if (_iconClassName != value)
                {
                    _iconClassName = value;
                    NotifyStateChanged();
                }
            }
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}

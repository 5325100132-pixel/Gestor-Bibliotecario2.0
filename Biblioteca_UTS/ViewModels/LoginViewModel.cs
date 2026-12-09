using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Biblioteca_UTS.Services;

namespace Biblioteca_UTS.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {private readonly DatabaseService _dbService;

        private string _usuarioOCorreo = string.Empty;
        public string UsuarioOCorreo
        {
            get => _usuarioOCorreo;
            set => SetProperty(ref _usuarioOCorreo, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        private bool _mostrarPassword;
        public bool MostrarPassword
        {
            get => _mostrarPassword;
            set
            {
                if (SetProperty(ref _mostrarPassword, value))
                {
                    OnPropertyChanged(nameof(OcultarPassword));
                }
            }
        }

        public bool OcultarPassword => !MostrarPassword;

        // Propiedades para los modales estilizados
        private bool _mostrarModalRecuperar;
        public bool MostrarModalRecuperar
        {
            get => _mostrarModalRecuperar;
            set => SetProperty(ref _mostrarModalRecuperar, value);
        }

        private bool _mostrarModalError;
        public bool MostrarModalError
        {
            get => _mostrarModalError;
            set => SetProperty(ref _mostrarModalError, value);
        }

        private string _tituloModalError = string.Empty;
        public string TituloModalError
        {
            get => _tituloModalError;
            set => SetProperty(ref _tituloModalError, value);
        }

        private string _mensajeModalError = string.Empty;
        public string MensajeModalError
        {
            get => _mensajeModalError;
            set => SetProperty(ref _mensajeModalError, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand RecuperarPasswordCommand { get; }
        public ICommand CerrarModalRecuperarCommand { get; }
        public ICommand CerrarModalErrorCommand { get; }

        public LoginViewModel(DatabaseService dbService)
        {
            _dbService = dbService;
            LoginCommand = new Command(async () => await IniciarSesionAsync());
            RecuperarPasswordCommand = new Command(() => MostrarModalRecuperar = true);
            CerrarModalRecuperarCommand = new Command(() => MostrarModalRecuperar = false);
            CerrarModalErrorCommand = new Command(() => MostrarModalError = false);
        }

        private async Task IniciarSesionAsync()
        {
            if (string.IsNullOrWhiteSpace(UsuarioOCorreo) || string.IsNullOrWhiteSpace(Password))
            {
                TituloModalError = "Campos vacíos";
                MensajeModalError = "Por favor ingresa tu correo o usuario y tu contraseña para continuar.";
                MostrarModalError = true;
                return;
            }

            var usuario = await _dbService.ValidarLoginAsync(UsuarioOCorreo, Password);

            if (usuario is not null)
            {
                UsuarioOCorreo = string.Empty;
                Password = string.Empty;
                await Shell.Current.GoToAsync("//Catalogo");
            }
            else
            {
                TituloModalError = "Acceso denegado";
                MensajeModalError = "Usuario o contraseña incorrectos.\n\nPrueba con: admin / 1234";
                MostrarModalError = true;
            }
        }
    }
}

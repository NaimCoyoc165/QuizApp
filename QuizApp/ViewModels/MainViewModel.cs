using QuizApp.Models;
using System.ComponentModel;

namespace QuizApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private BancoDePreguntas _preguntas;
        private Pregunta _preguntaActual;

        private string _textoDeLaPregunta;
        private string _textoDelResultado;

        public event PropertyChangedEventHandler? PropertyChanged;

       
        public string TextoDeLaPregunta
        {
            get => _textoDeLaPregunta;
            set
            {
                if (_textoDeLaPregunta != value)
                {
                    _textoDeLaPregunta = value;
                    OnPropertyChanged(nameof(TextoDeLaPregunta));
                }
            }
        }

        
        public string TextoDelResultado
        {
            get => _textoDelResultado;
            set
            {
                if (_textoDelResultado != value)
                {
                    _textoDelResultado = value;
                    OnPropertyChanged(nameof(TextoDelResultado)); 
                }
            }
        }

       
        public MainViewModel()
        {
            _preguntas = new BancoDePreguntas();
            _preguntaActual = _preguntas.GetPrimeraPregunta();
            TextoDeLaPregunta = _preguntaActual.Texto;
            TextoDelResultado = string.Empty;
        }

        public void IrAPreguntaSiguiente()
        {
            _preguntaActual = _preguntas.GetSiguientePregunta();
            TextoDeLaPregunta = _preguntaActual.Texto;
            TextoDelResultado = string.Empty;
        }

        public void IrAPreguntaAnterior()
        {
            _preguntaActual = _preguntas.GetPreguntaAnterior();
            TextoDeLaPregunta = _preguntaActual.Texto;
            TextoDelResultado = string.Empty;
        }

      
        public void VerificarRespuesta(bool respuestaDelUsuario)
        {
            if (respuestaDelUsuario == _preguntaActual.RespuestaEsCierto)
            {
                TextoDelResultado = "¡Correcto!";
            }
            else
            {
                TextoDelResultado = "Incorrecto.";
            }
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

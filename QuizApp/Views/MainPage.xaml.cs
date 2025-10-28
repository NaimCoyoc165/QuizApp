using QuizApp.ViewModels;

namespace QuizApp.Views;

public partial class MainPage : ContentPage
{
	private MainViewModel _viewModel;
	public MainPage()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        BindingContext = _viewModel;
    }

    private void OnPreviousQuestionButtonClicked(object sender, EventArgs e)
    {
        _viewModel.IrAPreguntaAnterior();
    }

    private void OnNextQuestionButtonClicked(object sender, EventArgs e)
    {
        _viewModel.IrAPreguntaSiguiente();
    }

    private void OnTrueButtonClicked(object sender, EventArgs e)
    {
         _viewModel.VerificarRespuesta(true);
    }

    private void OnFalseButtonClicked(object sender, EventArgs e)
    {
        _viewModel.VerificarRespuesta(false);
    }
}
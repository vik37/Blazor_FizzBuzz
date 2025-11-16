using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Blazor_FizzBuzz.Models;

namespace Blazor_FizzBuzz.Components.Validators
{
	public class FizzBuzzValidator : ComponentBase
	{
		private ValidationMessageStore _validationMessageStore;

		[CascadingParameter]
		private EditContext? CurrentEditContext {  get; set; }

		protected override void OnInitialized()
		{
			if(CurrentEditContext is null)
			{
				throw new InvalidOperationException($"{nameof(FizzBuzzValidator)} requires a cascading parameter if type {nameof(EditContext)}," +
					$"for example, you can use {nameof(FizzBuzzValidator)} instead an {nameof(EditForm)}");
			}

			_validationMessageStore = new(CurrentEditContext);

			CurrentEditContext.OnFieldChanged += (s, e) => ValidateField(e.FieldIdentifier);
			CurrentEditContext.OnValidationRequested += (s, e) => ValidateAllFields();
		}

		private void ValidateField(FieldIdentifier fieldIdentifier)
		{
			var fizzBuzz = CurrentEditContext?.Model as FizzBuzzModel 
				?? throw new InvalidOperationException($"{nameof(FizzBuzzValidator)} requires a model of type FizzBuzz.");

			// Clear previous errors for this field.
			_validationMessageStore.Clear(fieldIdentifier);

			if (fieldIdentifier.FieldName == nameof(FizzBuzzModel.FizzValue))
			{
				if (fizzBuzz.FizzValue >= fizzBuzz.BuzzValue)
				{
					_validationMessageStore.Add(fieldIdentifier, "The Fizz value must be less then the buzz value.");
				}
			}
			else if (fieldIdentifier.FieldName == nameof(FizzBuzzModel.BuzzValue))
			{
				if (fizzBuzz.BuzzValue <= fizzBuzz.FizzValue)
				{
					_validationMessageStore.Add(fieldIdentifier, "The Buzz value must be greater then the buzz value.");
				}
			}
			else if (fieldIdentifier.FieldName == nameof(FizzBuzzModel.StopValue))
			{
				int requiredStopValue = fizzBuzz.FizzValue * fizzBuzz.BuzzValue;
				if (fizzBuzz.StopValue < requiredStopValue)
				{
					_validationMessageStore.Add(fieldIdentifier, $"The Stop value must be greater then or equal to {requiredStopValue}.");
				}
			}
		}

		private void ValidateAllFields()
		{
			var fizzBuzz = CurrentEditContext?.Model as FizzBuzzModel
				?? throw new InvalidOperationException($"{nameof(FizzBuzzValidator)} requires a model of type FizzBuzz.");

			_validationMessageStore.Clear();

			//Validate All Fields
			ValidateField(new FieldIdentifier(fizzBuzz, nameof(FizzBuzzModel.FizzValue)));
			ValidateField(new FieldIdentifier(fizzBuzz, nameof(FizzBuzzModel.BuzzValue)));
			ValidateField(new FieldIdentifier(fizzBuzz, nameof(FizzBuzzModel.StopValue)));

			// Notify the edit context of the validation state changes.
			CurrentEditContext.NotifyValidationStateChanged();
		}
	}
}

using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;

/// <summary>A form in a dialog, which stays open with everything in it until it is saved.</summary>
public abstract class FormDialogBase : ComponentBase
{
    [CascadingParameter] protected IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject] protected FormSavingService FormSaving { get; set; } = default!;

    /// <summary>Raised when the page behind should reload: the form was saved, or what it is about was changed or deleted by somebody else.</summary>
    [Parameter] public EventCallback OnSaved { get; set; }

    /// <summary>Whether the form is being saved right now: until then it can't be changed or closed.</summary>
    protected bool IsSaving { get; private set; }

    protected async Task SaveAsync(Func<Task<SaveResult>> save)
    {
        if (IsSaving)
            return;

        IsSaving = true;
        var options = MudDialog.Options;
        await MudDialog.SetOptionsAsync(options with { BackdropClick = false, CloseOnEscapeKey = false });
        SaveResult result;
        try
        {
            result = await save();
        }
        finally
        {
            IsSaving = false;
            await MudDialog.SetOptionsAsync(options);
        }

        if (result == SaveResult.Saved)
            MudDialog.Close();
        if (result != SaveResult.Failed)
            await OnSaved.InvokeAsync();
    }
}

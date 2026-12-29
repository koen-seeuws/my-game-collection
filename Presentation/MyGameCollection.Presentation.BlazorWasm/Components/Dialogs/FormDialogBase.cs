using Microsoft.AspNetCore.Components;
using MudBlazor;
using MyGameCollection.Presentation.BlazorWasm.Services;

namespace MyGameCollection.Presentation.BlazorWasm.Components.Dialogs;

/// <summary>A form in a dialog, which stays open with everything in it until it is saved.</summary>
public abstract class FormDialogBase : ComponentBase
{
    [CascadingParameter] protected IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject] protected FormSavingService FormSaving { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;

    /// <summary>Raised when the page behind should reload: the form was saved, or what it is about no longer exists.</summary>
    [Parameter] public EventCallback OnSaved { get; set; }

    /// <summary>
    /// Deletes what the dialog is about, once the user confirmed that. Returns whether it is gone, also when somebody
    /// else was first: then the dialog closes. Empty for something new.
    /// </summary>
    [Parameter] public Func<Task<bool>>? OnDelete { get; set; }

    /// <summary>Whether the form is being saved right now: until then it can't be changed or closed.</summary>
    protected bool IsSaving { get; private set; }

    /// <summary>Whether it is being deleted right now: until then it can't be changed.</summary>
    protected bool IsDeleting { get; private set; }

    /// <summary>Whether the user is asked right now if it should be deleted.</summary>
    private bool _asking;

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

    /// <summary>Asks whether to delete what the dialog is about, whose name is its title, and deletes it if so.</summary>
    protected async Task DeleteAsync()
    {
        if (_asking || IsDeleting || OnDelete is null)
            return;

        _asking = true;
        var confirmed = await ConfirmDeleteAsync(DialogService, MudDialog.Title);
        _asking = false;
        if (!confirmed)
            return;

        IsDeleting = true;
        StateHasChanged();
        bool isGone;
        try
        {
            isGone = await OnDelete();
        }
        finally
        {
            IsDeleting = false;
        }

        if (!isGone)
            return;

        MudDialog.Close();
        await OnSaved.InvokeAsync();
    }

    /// <summary>Asks whether to delete something. The second click of a double click on Delete lands next to the question, so that doesn't close it.</summary>
    public static async Task<bool> ConfirmDeleteAsync(IDialogService dialogs, string? name) =>
        await dialogs.ShowMessageBoxAsync("Delete", $"Are you sure you want to delete '{name}'?", yesText: "Delete", cancelText: "Cancel",
            options: new DialogOptions { BackdropClick = false }) == true;
}

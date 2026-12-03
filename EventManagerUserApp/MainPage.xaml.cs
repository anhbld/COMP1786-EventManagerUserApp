
using Microsoft.Maui.Storage;
using System.Text.Json;

namespace EventManagerUserApp;

public partial class MainPage : ContentPage
{
    private readonly EventService eventService;
    private List<EventItem> allEvents = new();
    private HashSet<string> favouriteIds = new();
    private bool showingFavourites = false;

    public MainPage()
    {
        InitializeComponent();

        eventService = new EventService();

        string savedFavourites =
            Preferences.Get("FavouriteEventIds", "[]");

        favouriteIds =
            JsonSerializer.Deserialize<HashSet<string>>(savedFavourites)
            ?? new HashSet<string>();

        LoadEvents();
    }

    private async void LoadEvents()
    {
        try
        {
            StatusLabel.Text = "Loading events...";

            allEvents = await eventService.GetEventsAsync();

            ApplyFilters();

            if (allEvents.Count == 0)
            {
                StatusLabel.Text = "No events available.";
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = "Could not load events.";

            await DisplayAlert(
                "Firebase Error",
                ex.Message,
                "OK");
        }
    }

    private void OnSearchClicked(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void OnClearSearchClicked(object sender, EventArgs e)
    {
        SearchNameEntry.Text = "";
        SearchDateEntry.Text = "";

        ApplyFilters();
    }

    private void OnFavouriteClicked(object sender, EventArgs e)
    {
        if (sender is not Button button ||
            button.BindingContext is not EventItem selectedEvent)
        {
            return;
        }

        if (favouriteIds.Contains(selectedEvent.Id))
        {
            favouriteIds.Remove(selectedEvent.Id);
        }
        else
        {
            favouriteIds.Add(selectedEvent.Id);
        }

        Preferences.Set(
            "FavouriteEventIds",
            JsonSerializer.Serialize(favouriteIds)
        );

        ApplyFilters();

        StatusLabel.Text = "Favourites updated.";
    }

    private void OnShowFavouritesClicked(object sender, EventArgs e)
    {
        showingFavourites = !showingFavourites;

        ShowFavouritesButton.Text = showingFavourites
            ? "Show All Events"
            : "Show Favourites";

        ApplyFilters();
    }

    private void ApplyFilters()
    {
        string name = SearchNameEntry.Text?.Trim() ?? "";
        string date = SearchDateEntry.Text?.Trim() ?? "";

        var results = allEvents.Where(item =>
            (string.IsNullOrEmpty(name) ||
             item.Name.Contains(
                 name,
                 StringComparison.OrdinalIgnoreCase))
            &&
            (string.IsNullOrEmpty(date) ||
             item.Date.Contains(
                 date,
                 StringComparison.OrdinalIgnoreCase))
            &&
            (!showingFavourites ||
             favouriteIds.Contains(item.Id))
        ).ToList();

        EventsCollectionView.ItemsSource = results;

        StatusLabel.Text = showingFavourites
            ? $"Found {results.Count} favourite events."
            : $"Found {results.Count} events.";
    }
}

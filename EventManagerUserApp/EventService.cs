using Plugin.Firebase.Firestore;

namespace EventManagerUserApp;

public class EventService
{
    public async Task<List<EventItem>> GetEventsAsync()
    {
        var snapshot = await CrossFirebaseFirestore.Current
            .GetCollection("events")
            .GetDocumentsAsync<EventItem>();

        return snapshot.Documents
            .Select(document => document.Data)
            .ToList();
    }
}
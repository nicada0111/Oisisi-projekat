namespace SajamKnjiga.Core.Observer;

public class Subject
{
    private readonly List<IObserver> _observers;

    public Subject()
    {
        _observers = new List<IObserver>();
    }

    public void Subscribe(IObserver observer)
    {
        if (!_observers.Contains(observer))
        {
            _observers.Add(observer);
        }
    }

    public void Unsubscribe(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (IObserver observer in _observers.ToList())
        {
            observer.Update();
        }
    }
}

public interface IPublisher<out T>
{
    public void AddListener(IListener<T> listener);

    public void RemoveListener(IListener<T> listener);
}

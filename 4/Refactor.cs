// Сущность сама отвечает за своё состояние активности
public interface IActivatable
{
    bool IsActive { get; }
    event Action ActivityChanged; // Обраюотчик, что состояние активности изменилось
}

// Обёртка над коллекцией List для изменение состава или состояния элементов

// Коллекция управляется в рантайме
// Сущности регистрируются при спавне и удаляются при уничтожении
// Это позволяет отказаться от пересчёта каждый кадр
// и обновлять UI только при реальном изменении состояния

public class ActivatablesCollection
{
    private readonly List<IActivatable> _items = new();

    public event Action OnChanged;

    public IReadOnlyList<IActivatable> Items => _items;

    public void Add(IActivatable item)
    {
        if (item == null) 
        {
            return;
        }

        if (_items.Contains(item))
        { 
            return;
        }

        _items.Add(item);
        item.ActivityChanged += OnItemChanged;
        OnChanged?.Invoke();
    }

    public void Remove(IActivatable item)
    {
        if (item == null) 
        {
            return;
        }

        if (_items.Remove(item))
        {
            item.ActivityChanged -= OnItemChanged;
            OnChanged?.Invoke();
        }
    }

    private void OnItemChanged() => OnChanged?.Invoke();
}

// Использую подход реализации через UseCase дла раздиление логики от View, она не должна 
// знать как считать и что, она должна просто отображать результат на экран
public class CountActiveUseCase
{
    public int Execute(IEnumerable<IActivatable> items)
    {
        int count = 0;

        foreach (var item in items)
        {
            if (item != null && item.IsActive) 
            {
                count++;
            }
        }

        return count;
    }
}

public class CharactersView : MonoBehaviour
{
    [SerializeField] private Text _displayText;

    private ActivatablesCollection _collection;
    private CountActiveUseCase _useCase;

    public void Init(ActivatablesCollection collection)
    {
        // если Init вызовут повторно, то корректно переподпишемся
        if (_collection != null)
        {
            _collection.OnChanged -= UpdateView;
        }

        _collection = collection;
        _useCase = new CountActiveUseCase();

        _collection.OnChanged += UpdateView;
        UpdateView();
    }

    private void UpdateView()
    {
        int count = _useCase.Execute(_collection.Items);

        _displayText.text = $"Active characters: {count}";
    }

    private void OnDestroy()
    {
        if (_collection != null)
        {
            _collection.OnChanged -= UpdateView;
        }
    }
}

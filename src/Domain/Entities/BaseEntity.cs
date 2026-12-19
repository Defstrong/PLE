namespace Domain.Entities;

public class BaseEntity
{
    private Guid _id;
    private DateTime _createdAt;
    // private DateTime _updatedAt;
    public Guid Id
    {
        get
        {
            if (_id == Guid.Empty)
                _id = Guid.NewGuid();
            return _id;
        }
    }

    public DateTime CreatedAt
    {
        get
        {
            if(_createdAt == DateTime.MinValue)
                _createdAt = CustomDateTime.Now;
            return _createdAt;
        }
    }
    
    public DateTime UpdatedAt { get; set; }
}
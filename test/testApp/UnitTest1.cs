using githubactions.app;

namespace testApp;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        // Arrange 
        Employee emp= new Employee(30,100);
        
        //Act
        int sal = emp.totalSalary;

        // Assert
        Assert.Equal(3000,sal);
    }
}

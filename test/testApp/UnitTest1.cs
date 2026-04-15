using githubactions.app;

namespace testApp;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        // Arrange 
        Employee emp= new Employee(30,100,3000);
        
        //Act
        int sal = emp.totalSalary;

        // Assert
        Assert.Equal(3000,sal);
    }

    [Fact]
    public void Test_absence()
    {
        // Arrange 
            Employee emp = new Employee(21,120, 2800);
        // Act 
            int ded = emp.Deduction;
        // Assert
        Assert.Equal(280,ded);
    }

}

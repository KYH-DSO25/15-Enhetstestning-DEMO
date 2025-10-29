namespace ElevatorProject.Tests;

[TestClass]
public sealed class ElevatorTests
{
    [TestMethod]
    public void CheckMaxWeightAllowedReached_EmptyElevator_ReturnFalse()
    {
        // Arrange
        var myElevator = new Elevator(100);

        // Act
        var result = myElevator.CheckMaxWeightAllowedReached();

        // Assert
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void CheckMaxWeightAllowedReached_100MaxWeightWithSeveralEmployees_ReturnTrue()
    {
        // Arrange
        var myElevator = new Elevator(100);

        // employee 1
        var director = new Employee();
        director.Weight = 75;
        director.IsExecutive = true;

        // employee 2
        var producer = new Employee();
        producer.Weight = 85;

        // Act
        // Lägg till användare till hissen
        myElevator.InUser(director);
        myElevator.InUser(producer);
        var result = myElevator.CheckMaxWeightAllowedReached();

        // Assert
        Assert.IsTrue(result);
    }
    [TestMethod]
    public void InUser_AddUser100_SetWeightTo100()
    {
        // Arrange
        var myElevator = new Elevator(200);
        var director = new Employee();
        director.Weight = 100;

        // Act
        myElevator.InUser(director);
        var result = myElevator.CurrentWeight;
        int expected = 100;

        // Assert
        Assert.AreEqual(expected, result);

    }
    [TestMethod]
    public void OutUser_RemoveAllUsers_SetWeightToZero()
    {
        // Arrange
        var myElevator = new Elevator(200);
        // employee 1
        var director = new Employee();
        director.Weight = 75;
        director.IsExecutive = true;

        // employee 2
        var producer = new Employee();
        producer.Weight = 85;

        // Sätt in användarna
        myElevator.InUser(director);
        myElevator.InUser(producer);

        // Act
        myElevator.OutUser(director);
        myElevator.OutUser(producer);
        int expected = 0;
        int result = myElevator.CurrentWeight;

        // Assert
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void OutUser_SubtractingSeveralEmployeeWhoAreNotInTheElevator_CurrentWeightResult0()
    {
        // Arrange
        var myElevator = new Elevator(200);
        // employee 1
        var director = new Employee();
        director.Weight = 75;
        director.IsExecutive = true;

        // employee 2
        var producer = new Employee();
        producer.Weight = 85;

        // Act
        myElevator.OutUser(director);
        myElevator.OutUser(producer);
        int expected = 0;
        int result = myElevator.CurrentWeight;

        // Assert
        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public void GoToVipSection_EmployeeWithVipPass_ReturnTrue()
    {
        // Arrange
        var myElevator = new Elevator(200);
        var CEO = new Employee();
        CEO.Weight = 90;
        CEO.IsExecutive = true;

        // Act
        myElevator.InUser(CEO);
        var result = myElevator.GoToVipSection(CEO);

        // Assert
        Assert.IsTrue(result);
    }
    [TestMethod]
    public void GoToVipSection_EmployeeWithoutVipPass_ReturnFalse()
    {
        // Arrange
        var myElevator = new Elevator(200);
        var guard = new Employee();
        guard.Weight = 90;
        //guard.IsExecutive = false;

        // Act
        myElevator.InUser(guard);
        var result = myElevator.GoToVipSection(guard);

        // Assert
        Assert.IsFalse(result);
    }
    [TestMethod]
    public void GoToVipSection_EmptyElevator_ReturnFalse()
    {
        // Arrange
        var myElevator = new Elevator(200);
        var nullUser = new Employee();

        // Act
        var result = myElevator.GoToVipSection(nullUser);

        // Assert
        Assert.IsFalse(result);
    }
}

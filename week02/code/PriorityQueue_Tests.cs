using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Dequeue from an empty queue
    // Expected Result: InvalidOperationException with message "The queue is empty."
    // Defect(s) Found: None
    public void TestPriorityQueue_1_EmptyQueue_ThrowsException()
    {
        var priorityQueue = new PriorityQueue();

        var ex = Assert.ThrowsException<InvalidOperationException>(() =>
        {
            priorityQueue.Dequeue();
        });

        Assert.AreEqual("The queue is empty.", ex.Message);
    }

    [TestMethod]
    // Scenario: Enqueue a single item and dequeue it
    // Expected Result: The same value is returned
    // Defect(s) Found: None
    public void TestPriorityQueue_2_SingleItem()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("A", 5);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("A", result);
    }

    [TestMethod]
    // Scenario: Multiple items with different priorities
    // Expected Result: Item with highest priority is dequeued first
    // Defect(s) Found: None
    public void TestPriorityQueue_3_HighestPriorityRemoved()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("Low", 1);
        priorityQueue.Enqueue("High", 10);
        priorityQueue.Enqueue("Medium", 5);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("High", result);
    }

    [TestMethod]
    // Scenario: Multiple items with same highest priority (FIFO behavior)
    // Expected Result: First inserted item with highest priority is removed
    // Defect(s) Found: None
    public void TestPriorityQueue_4_FIFO_WithSamePriority()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("First", 10);
        priorityQueue.Enqueue("Second", 10);
        priorityQueue.Enqueue("Third", 5);

        var result = priorityQueue.Dequeue();

        Assert.AreEqual("First", result);
    }

    [TestMethod]
    // Scenario: Ensure queue continues working after a dequeue
    // Expected Result: Next highest priority item is returned correctly
    // Defect(s) Found: None
    public void TestPriorityQueue_5_MultipleDequeues()
    {
        var priorityQueue = new PriorityQueue();

        priorityQueue.Enqueue("A", 3);
        priorityQueue.Enqueue("B", 9);
        priorityQueue.Enqueue("C", 6);

        Assert.AreEqual("B", priorityQueue.Dequeue());
        Assert.AreEqual("C", priorityQueue.Dequeue());
        Assert.AreEqual("A", priorityQueue.Dequeue());
    }
}
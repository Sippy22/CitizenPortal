namespace Herbal_Tea_Blends.Services
{
    public class ParcelService
    {

        // Display the result

      
        public int StandardBags {  get; set; }
        public int LargeBags { get; set; }


        public void CalculatePackageSize(int quantity)
        {
            // Constants
            int pouchWeight = 55; // Weight of one tea pouch in grams
            int boxWeight = 50;   // Weight of one packaging box in grams
            int pouchesPerBox = 10; // Number of pouches per box
            int standardBagCapacity = 5000; // 5kg in grams
            int largeBagCapacity = 10000; // 10kg in grams

            // Calculate total pouch weight
            int totalPouchWeight = quantity * pouchWeight;

            // Determine the number of boxes required
            int numberOfBoxes = (int)Math.Ceiling((double)quantity / pouchesPerBox);

            // Calculate total weight including boxes
            int totalPackageWeight = totalPouchWeight + (numberOfBoxes * boxWeight);

            // Determine the number and type of bags required
            int standardBags = 0;
            int largeBags = 0;

            if (totalPackageWeight <= standardBagCapacity)
            {
                standardBags = 1;
            }
            else if (totalPackageWeight <= largeBagCapacity)
            {
                largeBags = 1;
            }
            else
            {
                largeBags = totalPackageWeight / largeBagCapacity;
                int remainingWeight = totalPackageWeight % largeBagCapacity;

                if (remainingWeight > 0)
                {
                    if (remainingWeight <= standardBagCapacity)
                    {
                        standardBags = 1;
                    }
                    else
                    {
                        largeBags++; // Use another large bag if remaining weight > 5kg
                    }
                }
            }

            // Assign values to properties
            StandardBags = standardBags;
            LargeBags = largeBags;

            // Logging (for debugging)
            Console.WriteLine($"Total weight (including boxes): {totalPackageWeight / 1000.0} kg");
            Console.WriteLine($"Number of boxes used: {numberOfBoxes}");
            Console.WriteLine("Paxi bags required:");
            Console.WriteLine($"  - Standard Bags: {StandardBags}");
            Console.WriteLine($"  - Large Bags: {LargeBags}");
        }

    }
}

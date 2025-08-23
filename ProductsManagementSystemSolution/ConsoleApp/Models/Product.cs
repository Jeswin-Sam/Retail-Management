// For Custom Exceptions
using ConsoleApp.Exceptions;

// For Validations and Category enum
using ConsoleApp.Utilities;



namespace ConsoleApp.Models

{

    //This is the base class
    internal abstract class Product
    {

        public int ProductId { get; set; }

        public string Name { get; set;}

        public Category Category { get;}

        public int Quantity { get; set; }

        public float Price { get; set; }


        protected Product(int productId ,Category category, string name, int quantity, float price) {

            //validator here later
            ProductId = productId;

            Category = category;

            Validator.NameCheck(name);
            Name = name;

            //validator here later
            Quantity = quantity;    //default 0

            //validator here later
            Price = price;  //default 0

        }


        public void Update(String? name = null, int? quantity=null, float? price = null)
        {

            try
            {


                if (name != null)
                {
                    
                    Validator.NameCheck(name);
                    Name = name;
                }

                if(quantity != null)
                {
                    //validator here later
                    Quantity = (int) quantity;
                }

                if(price != null)
                {
                    //validator here later
                    Price = (float) price;
                }



            }
            catch (Exception ex)
            {

                throw new ProductUpdateException("Error Updating Product: "+ex);

            }



        }
        //Category cannot be changed


        // Enforcing each product to implement their own Detail string for ToString override
        public abstract string ProductDetailString();

        public override string ToString()
        {
            return ProductDetailString();
        }




    }



    }
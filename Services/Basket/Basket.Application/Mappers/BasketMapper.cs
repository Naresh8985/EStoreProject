using Basket.Core.DTOs;
using Basket.Core.Models;

namespace Basket.Application.Mappers
{
    public static class BasketMapper
    {
        public static BasketCheckOutDTO ToMapBasket(
            this BasketCheckOut basketCheckOut)


        {
            if (basketCheckOut == null)
            {
                return null;
            }

            return new BasketCheckOutDTO(
                basketCheckOut.UserName,
                basketCheckOut.CartItems.ToMapCarts());
        }
            

        public static List<CartInformationDTO> ToMapCarts(
            this List<CartInformation> cartInformations)
        {
            List<CartInformationDTO> cartInformationDTOs = new();

            if (cartInformations == null)
            {
                return cartInformationDTOs;
            }

            foreach (CartInformation cartInformation in cartInformations)
            {
                cartInformationDTOs.Add(cartInformation.ToMapCart());
            }

            return cartInformationDTOs;
        }

        public static CartInformationDTO ToMapCart(
            this CartInformation cartInformation)
        {
            if (cartInformation == null)
            {
                return null;
            }

            return new CartInformationDTO(
                cartInformation.ProductID,
                cartInformation.ProductName,
                cartInformation.ProductDescription,
                cartInformation.ProductImage,
                cartInformation.ProductPrice,
                cartInformation.ProductQuantity);
        }
    }
}
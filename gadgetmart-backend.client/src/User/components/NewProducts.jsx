import { useContext, useEffect, useState } from "react";
import { getAllGadgets } from "../../components/Gadgets";
import styled from "styled-components";
import Center from "./Center";
import Button from "./Button";
import CartIcon from "./icons/CartIcon";
import { Link } from "react-router-dom";
import { CartContext } from "./CartContext";

const ProductWrapper = styled.div`

`;

const ProductsGrid = styled.div`
   display: grid;
    grid-template-columns: 1fr 1fr;
    gap: 30px;
    margin: 0 10px;
          @media screen and (min-width: 768px){
    grid-template-columns: 1fr 1fr 1fr 1fr;
    gap: 20px;
    margin: 0 ;

          }
   
`;
const WhiteBox = styled(Link)`
    background-color: #fff;
    padding: 20px;
    height: 180px;
    text-align: center;
    display: flex;
    align-items: center;
    justify-content: center;
    border-radius: 10px;
    img{
        max-width: 100%;
        max-height: 150px;
    }
`;
const Title = styled(Link)`
    font-weight: normal;
    font-size: 0.9rem;
    margin:0;
`;
const ProductInfoBox = styled.div`
    margin-top : 5px;
`;
const PriceRow = styled.div`
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-top: 2px;
    
`;
const Price = styled.div`
    font-size: 1.2rem;
    font-weight: bold;
`;

const Header = styled.h2`
    font-size: 2rem;
    margin: 30px 0 20px ;
`;

function NewProducts(){
     const [gadgets, setGadgets] = useState([]);

    useEffect(()=> {
        getAllGadgets().then((data)=> {
            const limited = data.slice(-9);
            setGadgets(limited);
        })
        .catch(console.error);
    }, []);

    const {setCartProducts} = useContext(CartContext);
    function addToCart(product){
        setCartProducts(prev => [...prev, product])

    }

    
    return(
      <Center>
      <Header>New Arrivals</Header>
         <ProductsGrid>
                  {gadgets.map(g => (
                    <ProductWrapper>
                           <WhiteBox to={`products/product/ProductDetail/`+g.gadgetId} > 
                            <div> 
                             <img src={g.imageUrls[0]} alt={g.brand} />

                            </div>
                            
                            </WhiteBox>
                            <ProductInfoBox>
                                 <Title to={`products/product/ProductDetail/`+g.gadgetId} > {g.brand} </Title>
                                 <PriceRow>
                                    <Price>
                                      &#x20A6;{g.price}
                                   </Price>
                                    
                                     <Button onClick={() => addToCart(g.gadgetId)} primary outline > Add to cart </Button>
                                    
                                 </PriceRow>
                                
                            </ProductInfoBox>
                           
                    </ProductWrapper>
                
                ))}
         </ProductsGrid>
      </Center>
    )
}
export default NewProducts;
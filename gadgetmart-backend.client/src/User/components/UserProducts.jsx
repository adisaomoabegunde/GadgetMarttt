import Center from "./Center";
import Header from "./Header";
import styled from "styled-components";
import { useEffect, useState, useContext } from "react";
import { getAllGadgets } from "../../components/Gadgets";
import { Link } from "react-router-dom";
import Button from "./Button";
import { CartContext } from "./CartContext";


const H1 = styled.h1`
  font-size: 1.5em;
  margin: 10px;
  font-weight: bold;
  color: #000;
`;
const ProductWrapperr = styled.div`

`;
const ProductGrid = styled.div`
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
const WhiteBoxx = styled(Link)`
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
const Titlee = styled(Link)`
    font-weight: normal;
    font-size: 0.9rem;
    margin:0;
`;
const ProductInfoBoxx = styled.div`
    margin-top : 5px;
`;
const PriceRoww = styled.div`
    display: flex;
    align-items: center;
    justify-content: space-between;
    margin-top: 2px;
`;
const Pricee = styled.div`
    font-size: 1.2rem;
    font-weight: bold;
`;

function UserProducts(){
     const [gadgets, setGadgets] = useState([]);
     
    
        useEffect(()=> {
            getAllGadgets().then((data)=> {
                setGadgets(data);
            })
            .catch(console.error);
        }, []);

         const {setCartProducts} = useContext(CartContext);
            function addToCart(product){
                setCartProducts(prev => [...prev, product])
        
            }
    return(
        <>
            <Header/>
            <Center>
                <H1>All Products</H1>
                <ProductGrid>
                        {gadgets.map(g => (
                            <ProductWrapperr>
                                <WhiteBoxx to={`product/ProductDetail/`+g.gadgetId} > 
                                    <div> 
                                    <img src={g.imageUrls[0]} alt={g.brand} />

                                    </div>
                                    
                                    </WhiteBoxx>
                                    <ProductInfoBoxx>
                                        <Titlee to={`product/ProductDetail/`+g.gadgetId} > {g.brand} </Titlee>
                                        <PriceRoww>
                                            <Pricee>
                                            &#x20A6;{g.price}
                                        </Pricee>
                                            
                                            <Button onClick={() => addToCart(g.gadgetId)} primary outline > Add to cart </Button>
                                            
                                        </PriceRoww>
                                        
                                    </ProductInfoBoxx>
                                
                            </ProductWrapperr>
                        
                        ))}
                </ProductGrid>
            </Center>
            
        </>
    )
}
export default UserProducts;
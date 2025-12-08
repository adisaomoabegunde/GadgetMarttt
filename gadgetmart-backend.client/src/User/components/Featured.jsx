import Center from "./Center";
import styled from "styled-components";
import Button from "./Button";
import ButtonLink from "./ButtonLink";
import CartIcon from "./icons/CartIcon";


const Bg = styled.div`
    background-color: #222;
    color:#fff;
    padding: 50px 0;
`;
const Title = styled.h1`
    margin: 0;
    font-weight: normal;
    font-size: 1.5rem;
    color:#fff;
        @media screen and (min-width: 768px){
    font-size: 3rem;

        }
`;
const Desc = styled.p`
    color: #aaa;
    font-size: .8rem;
`;
const ColumnsWrapper = styled.div`
    display: grid;
    grid-template-columns: 1fr;
    gap: 40px;
    img{
        max-width: 100%;   
        max-height: 250px;
        display: block;
        margin: 0 auto;
    }   
        div:nth-child(1) {
            order: 2;
        }

     @media screen and (min-width: 768px){
        grid-template-columns: 1.1fr 0.9fr;
        div:nth-child(1) {
            order: 0;
        }
        img{
        max-width: 100%;   
    }  
     }
`;

const Column = styled.div`
    display: flex;
    align-items: center;
  
`;
const ButtonsWrapper = styled.div`
    display: flex;
    gap: 10px;
    margin-top: 25px;
`;


function Feartured(){
    return(
        <Bg>
          <Center>
            <ColumnsWrapper>
                <Column>
                    <div>
                           <Title>Macbook 14 pro </Title>
            <Desc>Supercharged by M2 Pro or M2 Max, MacBook takes its power and efficiency further than ever. It delivers exceptional performance whether it is plugged in or not, and now has ever long lasting battery  </Desc>
            <ButtonsWrapper>
                 <ButtonLink to={"/user/"} white={1} outline={1} >Sign In  </ButtonLink>
                <Button white={1} >
                   <CartIcon/>

                    Add to cart
                    
                    </Button>
            </ButtonsWrapper>
                    </div>
                </Column>

                <Column>
                    <img src="https://png.pngtree.com/png-vector/20240623/ourmid/pngtree-apple-macbook-on-transparent-background-png-image_12823123.png" alt="looooooo" />
                </Column>
            </ColumnsWrapper>
           
          </Center>
        </Bg>
    )
}
export default Feartured;
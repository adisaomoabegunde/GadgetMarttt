import { Link } from "react-router-dom";
import styled from "styled-components";
import Center from "./Center";
import { useContext, useState } from "react";
import { CartContext } from "./CartContext";
import BarsIcon from "./icons/Bars";


    const StlyedHeader = styled.header`
        background-color: #222;
        
    `;
    const Logo = styled(Link)`
        color:#fff;
        text-decoration: none;
        font-size: 20px;
        
        position: relative;
        z-index: 3;
    `;

    const Wrapper = styled.div`
        display: flex;
        justify-content: space-between;
        padding: 20px 0;
    `;
    const StyledNav = styled.nav`
        ${props => props.mobileNavActive ? `
            display: block;
            
            ` : `
            display: none;
            `}
       
        gap: 15px;
        position: fixed;
        top: 0;
        bottom: 0;
        left:0;
        right:0;
        padding: 70px 20px 20px;
        background-color: #222;
        @media screen and (min-width: 768px){
            display: flex;
            position: static;
            padding:0;
        }
    `;
    const NavLink = styled(Link)`
        display:block;
        color: #aaa;
        text-decoration: none;
        padding: 10px 0;
         @media screen and (min-width: 768px){
            padding:0;
         }

    `;
    const NavButton = styled.button`
        background-color: transparent;
        width: 30px;
        height: 30px;
        border:0;
        color: white;
        cursor: pointer;
        position: relative;
        z-index: 3;
        @media screen and (min-width: 768px){
            display: none;
        }
    `;

function Header(){
    const {cartProducts} = useContext(CartContext);
    const [mobileNavActive, setMobileNavActive]= useState(false);


    return(
        <StlyedHeader>

            <Center>
                <Wrapper>
                    <Logo to={'/user'}>GadgetMart</Logo>
                        <StyledNav mobileNavActive={mobileNavActive}>
                            <NavLink to={'/user'}>Home</NavLink>
                            <NavLink to={'/user/products'}>All products</NavLink>
                            <NavLink to={'/user/categories'}>Categories</NavLink>
                            <NavLink to={'/user/account'}>Account</NavLink>
                            <NavLink to={'/user/cart'}>Cart ({cartProducts?.length})</NavLink>
                            
                        </StyledNav>
                        <NavButton onClick={() => setMobileNavActive(prev => !prev)}>
                            <BarsIcon />
                        </NavButton>
                </Wrapper>
            </Center>
        </StlyedHeader>
    )
}
export default Header;

import { useEffect, useState } from "react";
import { Link, useSearchParams } from "react-router-dom";
import { useRef } from "react";
import Center from "./Center";
import Header from "./Header";
import styled from "styled-components";
import StyledLink from "./ButtonLink";


const ColumnWrapper = styled.div`
  display: grid;
  grid-template-columns: 1.2fr .8fr;
  gap: 40px;
  margin-top: 40px;
`;
const Boxx = styled.div`
  background-color : #fff;
  border-radius: 10px;
  padding: 30px;
`;
const H1 = styled.h1`
  font-size: 30px;
  font-weight: bold;
  color: #000;
`;

export default function CheckoutSuccess() {
  const [searchParams] = useSearchParams();
  const sessionId = searchParams.get("session_id");
  const [status, setStatus] = useState("Saving your order...");
  const hasSaved = useRef(false);

  useEffect(() => {
    // if (!sessionId) {
    //   setStatus("No session id found in URL.");
    //   return;
    // }
    if(hasSaved.current) return;
    hasSaved.current = true;

    // 1️⃣ Read raw value from localStorage
    const raw = localStorage.getItem("pendingOrder");
    if (!raw) {
      setStatus("No order information found.");
      return;
    }

    // 2️⃣ Safely parse JSON
    let order;
    try {
      order = JSON.parse(raw);
    } catch (err) {
      console.error("Failed to parse pendingOrder from localStorage:", err, raw);
      setStatus("Order data is corrupted. Please try again or contact support.");
      return;
    }

    // 3️⃣ Prevent saving the same session twice
    const key = `order_saved_${sessionId}`;
    if (localStorage.getItem(key)) {
      console.log("Order already saved for session", sessionId);
      setStatus("Order already saved.");
      return;
    }

    async function saveOrder() {
      try {
        const res = await fetch(
          "https://localhost:7030/api/Payment/save-order",
          {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
              sessionId,
              name: order.name,
              email: order.email,
              city: order.city,
              postalCode: order.postalCode,
              streetAddress: order.streetAddress,
              country: order.country,
              items: order.items, // [{ id, quantity, unitPrice }]
            }),
          }
        );

        const data = await res.json();

        if (!res.ok) {
          console.error("Save order error:", data);
          setStatus("Payment succeeded, but failed to save order.");
          return;
        }

        // mark this session as saved
        localStorage.setItem(key, "1");

        // clear local data
        localStorage.removeItem("pendingOrder");
        localStorage.removeItem("cart");

        setStatus("Payment successful! Your order has been saved.");
      } catch (err) {
        console.error("Save order exception:", err);
        setStatus("Payment succeeded, but error saving order.");
      }
    }

    saveOrder();
  }, [sessionId]);

  return (
    <>  
      <Header />
      <Center>
          <ColumnWrapper>
            <Boxx>
              <H1>Thanks for your order!</H1>
              <p>{status}</p>
                <p>We will email you  when your order will be sent.</p><br />
                <StyledLink to="/user" black>Back to home page</StyledLink>
            </Boxx>
          </ColumnWrapper>
       
      </Center>
       
    </>
 
  );
}
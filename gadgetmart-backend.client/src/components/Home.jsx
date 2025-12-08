import { useEffect, useState } from 'react';
import Nav from './Nav';
import Layout from './Layout';


function Home() {
    const[userInfo, setUserInfo] = useState({});
       useEffect(()=>{
        const user = localStorage.getItem("user");
        if(user){

             fetch("https://localhost:7030/api/gadgetmart/home/" + user, {
            method: "GET",
            credentials: "include"
        }).then(response => response.json()).then(data => {
            setUserInfo(data.userInfo);
            console.log("user info: ", data.userInfo)
        }).catch(error => {
            console.log("Error home page: ", error)
        });

        }
       
    },[])
    return (
      <Layout>
        <div className="text-blue-900 flex justify-between">
            <div>
            <h2 className='text-xs sm:text-sm md:text-base'> Hello, <b>{userInfo.name}</b> </h2>

            </div>
            <div>
                <h1>{userInfo.email}</h1>
                <h2 className='text-xs sm:text-sm md:text-base'>{userInfo.name}</h2>
            </div>
        </div>
      </Layout>
    )
}

export default Home;
import React from 'react';
import ReactDOM from 'react-dom';


function Shares(){
  const someData = [ 
  {
  stock_name: "EFX",
  company_name: "Equifax Inc",
  price: 163.55,
  currency: "USD",
  change: "+9.03"
  }, 
  {
  stock_name: "IRM",
  company_name: "Iron Mountain Inc",
  price: 33.21,
  currency: "USD",
  change: "+1.42"
  }, 
  {
  stock_name: "NTAP",
  company_name: "NetApp Inc",
  price: 54.81,
  currency: "USD",
  change: "-6.01"
  }, 
  {
  stock_name: "CTL",
  company_name: "Centurylink Inc",
  price: 13.79,
  currency: "USD",
  change: "-1.37"
  } ]

  let rows =[];
  for(let index = 0; index < someData.length; index++){
      let change = parseInt(someData[index].change);
      let backgroundcolor_change = change > 0 ? "green" : "red";
      rows.push(<tr key={index}>
              <td style={{border: '2px solid green'}}>{someData[index].stock_name}</td>
              <td style={{border: '2px solid red'}}>{someData[index].company_name}</td>
              <td style={{border: '1px solid black'}}>{someData[index].price}</td>
              <td style={{border: '1px solid black'}}>{someData[index].currency}</td>
              <td style={{border: '1px solid black', backgroundColor:backgroundcolor_change}}>{someData[index].change}</td>
          </tr>)
  }
  return(<table style={{border: "1px solid black", backgroundColor: "bisque"}}><tr style={{border: "1px solid black;"}}><th>stock name</th><th>company name</th><th>price</th><th>currency</th><th>change</th></tr>
          <tbody>
              {rows}
          </tbody>
      </table>);
}

function CurrentDate(){
  const currentdate = new Date().toLocaleDateString();
  return <h2>Сегодня {currentdate}</h2>;
}

const alph = ['a', 'b', 'c', 'd', 'e', 'f', 'g', 'h'];
const nums = ['8', '7', '6', '5', '4', '3', '2', '1'];
function Chess(){
    const board = [];
    let row = [];
    let row_start_end = [];

    row_start_end.push(<div style={{width:"11px"}}></div>)
    for(let ind = 1; ind < 9; ind++){
        row_start_end[ind] = <div style={{ display: 'inline-block', backgroundColor: "bisque",  width: '50px', height: '20px', textAlign: 'center' }}>{alph[ind-1]}</div>;
    }
    row_start_end.push(<div style={{width: "11px"}}></div>)

    board.push(<div style={{display:"flex"}}>{row_start_end}</div>);
    for(let i = 1; i < 9; i++){
        row = [];
        row[0] = <div style={{backgroundColor: "bisque", width:"11px"}}>{nums[i-1]}</div>;
        for(let j = 0; j < 8; j++){
            const isWhite = (i+j)%2 == 0;
            row.push(<div style={{backgroundColor:isWhite ? "white" : "black", width: "50px", height:"50px"}}></div>)
        }
        row.push(<div style={{backgroundColor: "bisque", width:"11px"}}>{nums[i-1]}</div>);
        board.push(<div style={{display:"flex"}}>{row}</div>);
    }
    board.push(<div style={{display:"flex"}}>{row_start_end}</div>);
    return(<div style={{width:"400px", height:"400px"}}>{board}</div>);
}

function App(){
  return(<div>
    <Shares />
    <CurrentDate />
    <Chess />
  </div>);
}
ReactDOM.render(<App />, document.getElementById('root'));
export default App;

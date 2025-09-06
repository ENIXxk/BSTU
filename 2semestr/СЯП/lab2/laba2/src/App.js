import React from 'react';
import ReactDOM from 'react-dom';

///////////////////////////////////////////////////////////////////////////////
class Clock extends React.Component {
  constructor(props) {
    super(props);
    this.state = { date: new Date() };
  }

  componentDidMount() {
    this.timerID = setInterval(
      () => this.tick(),
      1000
    );
  }

  componentWillUnmount() {
    clearInterval(this.timerID);
  }

  tick() {
    this.setState({
      date: new Date()
    });
  }

  render() {
    let hours = this.state.date.getHours();
    const minutes = this.state.date.getMinutes();
    const seconds = this.state.date.getSeconds();
    
    hours = hours + this.props.markzone;

    if (this.props.mark === 12) {
      hours = hours % 12;
      hours = hours ? hours : 12;
    }

    const time = `${hours}:${minutes < 10 ? `0${minutes}` : minutes}:${seconds < 10 ? `0${seconds}` : seconds}`;

    return (
      <div>
        <h2>Текущее время: {time}</h2>
      </div>
    );
  }
}
///////////////////////////////////////////////////////////////////////////////

class JobMenu extends React.Component{
  constructor(props){
    super(props);
    this.state = {job: null}; 
  }
  jobChoice = (event) => {
    if(event.target.checked){
      this.setState({job: event.target.value});
    } else {
      this.setState({job: null});
    }
  };


  jobMenu(){
    const {job} = this.state;
    if(job === "devop"){
      return(<div>
        <h2>Все для разработчика!</h2>
        <ul>
          <li><a href = "https://developer.mozilla.org/en-US/">Mozilla-web</a></li>
          <li><a href="https://www.codewars.com/"></a>Codewars</li>
          <li><a href="https://leetcode.com/">Leetcode</a></li>
          <li><a href="https://javarush.com/">JavaRush</a></li>
          <li><a href="https://metanit.com/">Metanit</a></li>
          <li><a href="https://stackoverflow.com/">Stack Overflow</a></li>
          <li><a href="https://github.com/">Git-Hub</a></li>
        </ul>
      </div>);
    }
    else if(job === "medicine"){
      return(
        <div>
          <h2>Все для медика!</h2>
          <ul>
          <li><a href = "https://www.bmj.com/company/">BMJ</a></li>
          <li><a href="https://www.sermo.com/"></a>Sermo</li>
          <li><a href="https://www.msdmanuals.com/ru/">MSD справочник</a></li>
          <li><a href="https://docsfera.ru/">DocSfera</a></li>
          <li><a href="https://metanit.com/">Metanit</a></li>
          <li><a href="https://umedp.ru/">Портал UMEDP</a></li>
          <li><a href="https://www.who.int/ru">ВОЗ</a></li>
        </ul>
        </div>
      );
    }
    /////
    else if(job === "archit"){
      return(
        <div>
          <h2>Все для архитектора!</h2>
          <ul>
          <li><a href = "https://www.archdaily.com/">ArchDaily</a></li>
          <li><a href="https://ru.pinterest.com/"></a>Pinterest</li>
          <li><a href="https://issuu.com/">Issuu</a></li>
          <li><a href="https://color.adobe.com/ru/">Adobe Color</a></li>
          <li><a href="https://architizer.com/">Architizer</a></li>
          <li><a href="https://www.architonic.com/en">Architonic</a></li>
          <li><a href="https://afasiaarchzine.com/">Afasia-archzine</a></li>
        </ul>
        </div>
      );
    }
    //////
    else if(job === "gamedev"){
      return(
        <div>
          <h2>Все для разработчика игр!</h2>
          <ul>
          <li><a href = "https://elysiummods.com/">Elysium Mods</a></li>
          <li><a href="https://make-games.ru/"></a>Make Games</li>
          <li><a href="https://gamemaker.io/ru">Gamemaker</a></li>
          <li><a href="https://www.stencyl.com/">Stencyl</a></li>
          <li><a href="https://metanit.com/">Metanit</a></li>
          <li><a href="https://gamedev.ru/">GameDev</a></li>
          <li><a href="https://github.com/">Git-Hub</a></li>
        </ul>
        </div>
      );
    }
    //////
    else if(job === "phis"){
      return(
        <div>
          <h2>Все для физика-ядерщика!</h2>
          <ul>
          <li><a href = "https://www.bmj.com/company/">Institute Of Physics</a></li>
          <li><a href="https://www.aip.org/"></a>American Institute Of Physics</li>
          <li><a href="https://www.aps.org/">American Physical Society</a></li>
          <li><a href="https://www.physicsforums.com/">Physics Forums</a></li>
          <li><a href="https://www.optica.org/">Optica</a></li>
          <li><a href="https://sciencing.com/">Sciencing</a></li>
          <li><a href="https://www.physicsclassroom.com/">The Physics Classrom</a></li>
        </ul>
        </div>
      );
    }
   }

render(){
  return(<div><h1>Профессии</h1>
  <div><input type="checkbox" id="devop" value="devop" onChange={this.jobChoice}></input>
  <label>Разработчик ПО</label>
  </div>
  <div><input type="checkbox" id="medicine" value="medicine" onChange={this.jobChoice}></input>
  <label>Медик</label>
  </div>
  <div><input type="checkbox" id="archit" value="archit" onChange={this.jobChoice}></input>
  <label>Архитектор</label>
  </div>
  <div><input type="checkbox" id="gamedev" value="gamedev" onChange={this.jobChoice}></input>
  <label>Разработчик игр</label>
  </div>
  <div><input type="checkbox" id="phis" value="phis" onChange={this.jobChoice}></input>
  <label>Физик-ядерщик</label>
  </div>
  {this.jobMenu()}
  </div>)
}
}



function App(){
  return(<div>
    <Clock mark={24} markzone={0} />
    <JobMenu />
  </div>)
}

ReactDOM.render(<App />, document.getElementById("root"));

export default App;

import React, {setState} from 'react';

class InfoForm extends React.Component{
  constructor(props){super(props);
  this.state = {name: '',
  nameError: null,
  email: '',
  emailError: null,
  post: '',
  gender: '',
  genError: null,
  submissions: []
  };
}

  nameChange = (event) => {
    this.setState({name: event.target.value});
  }

  emailChange = (event) => {
    this.setState({email: event.target.value});//////
  }

  postChange = (event) => {
    this.setState({post: event.target.value});
  }
  
  genChange = (event) => {
    this.setState({gender: event.target.value});
  }

  checkName = () => {
    if(this.state.name.trim().length < 2){
      this.setState({nameError: "Некорректное имя!!!"});
      return false;
    }
    else{
      this.setState({nameError: 'Все окей, мэнчик.'});
      return true;
    }
  }

  checkEmail = () =>{
    const emailText = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,10}$/;
    if(!emailText.test(this.state.email)){
      this.setState({emailError: false});
      return false;
    }
    else{
      this.setState({emailError: true});
      return true;
    }
  }

  checkGen = () => {
    if(this.state.gender === ''){
      this.setState({genError: "Пол не выбран!!!"});
      return false;
    }
    else{
      this.setState({genError: 'Все окей, мэнчик.'});
      return true;
    }
  }

  resetForm = () => {
    this.setState({
      name: '',
      nameError: null,
      email: '',
      emailError: null,
      post: '',
      gender: '',
      genError: null
    });
  }

  handleSubmit = (event) => {
    event.preventDefault();
    if(!this.checkName() || !this.checkEmail() || !this.checkGen()){
    alert("Некорректно введены данные!!!");}
  else{
    this.setState(prevState => ({
      submissions: [...prevState.submissions, {
        name: this.state.name,
        email: this.state.email,
        post: this.state.post,
        gender: this.state.gender
      }],
    }));
    alert("Все ок!!!");
    this.resetForm();
  }};

  render(){
    return(
      <div>
      <form onSubmit={this.handleSubmit}>
        <input type='text' value={this.state.name} onChange={this.nameChange} onBlur={this.checkName}></input><br/>
        <input type='text' value={this.state.email} onChange={this.emailChange} onBlur={this.checkEmail}></input><br/>
        <input type='text' value={this.state.post} onChange={this.postChange}></input><br/>
        <label><input type='radio' value='male' name='gender' checked={this.state.gender === 'male'} onChange={this.genChange} onBlur={this.checkGen}></input>мужской</label>
        <label><input type='radio' value='female' name='gender' checked={this.state.gender === 'female'} onChange={this.genChange} onBlur={this.checkGen}></input>женский</label><br/>
        <input type='submit' value="Отправить"></input>
      </form><br/>  
      <table style={{border: "1px solid black", backgroundColor: "bisque"}}>
      <thead>
        <tr>
          <th>Имя</th>
          <th>Email</th>
          <th>Сообщение</th>
          <th>Пол</th>
        </tr>
      </thead>
      <tbody>
        {this.state.submissions.map((submission, index) => (
          <tr key={index}>
            <td style={{border: "1px solid black"}}>{submission.name}</td>
            <td style={{border: "1px solid black"}}>{submission.email}</td>
            <td style={{border: "1px solid black"}}>{submission.post}</td>
            <td style={{border: "1px solid black"}}>{submission.gender}</td>
          </tr>
        ))}
      </tbody>
    </table>
    </div>
    )
  }
}
export default InfoForm;
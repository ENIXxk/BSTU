function task_0(){
    let tags = document.all;
    for(let i = 0; i < tags.length; i++) 
    {
    console.log(i + " " + tags[i].tagName);
    }
}
function task_1(){
    for(let iter = 0; iter < document.body.childNodes.length; iter++){
        console.log(document.body.childNodes[iter]);
    }
}
function task2_0(){
    let elem = document.querySelectorAll("span")[0];
    console.log(elem.innerHTML)
}
function task2_1(){
    elem = document.getElementsByTagName("span")[0];
    console.log(elem.textContent);
}
function task2_2(){
    elem = document.getElementById("third");
    console.log(elem.innerHTML)
}
function task3(){
    sum_marks = 0;
    marks = document.getElementsByTagName('td');
    for(let i = 0; i < marks.length; i++){
        sum_marks += parseInt(marks[i].innerHTML);
    }
    console.log(sum_marks / marks.length);
    let inspan = document.getElementById("span_1");
    let sr_ball = sum_marks / marks.length;
    inspan.innerHTML = inspan.innerHTML + "Средний балл: " + String(sr_ball);
}
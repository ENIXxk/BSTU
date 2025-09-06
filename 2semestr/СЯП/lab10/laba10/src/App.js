import './App.css';
import React, { useState } from 'react'
import SortTable from './SortTable.js';
import OrderForm from './orderForm.js';

function App() {
  return(
      <div>
          <SortTable />     
          <OrderForm />     
      </div>
  )
}

export default App;
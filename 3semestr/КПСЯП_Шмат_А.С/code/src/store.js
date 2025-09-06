import { createStore } from 'redux';

const initialState = {
    favoriteGames: []
};
const ADD_FAVORITE = 'ADD_FAVORITE';
const REMOVE_FAVORITE = 'REMOVE_FAVORITE';
const SET_FAVORITES = 'SET_FAVORITES';
const reducer = (state = initialState, action) => {
    switch (action.type) {
        case ADD_FAVORITE:
            return {
                ...state,
                favoriteGames: [...new Set([...state.favoriteGames, action.payload])]
            };
        case REMOVE_FAVORITE:
            return {
                ...state,
                favoriteGames: state.favoriteGames.filter(game => game !== action.payload)
            };
        case SET_FAVORITES:
            return {
                ...state,
                favoriteGames: action.payload
            };
        default:
            return state;
    }
};

const store = createStore(reducer);

export const addFavorite = (gameName) => ({ type: ADD_FAVORITE, payload: gameName });
export const removeFavorite = (gameName) => ({ type: REMOVE_FAVORITE, payload: gameName });
export const setFavorites = (favorites) => ({ type: SET_FAVORITES, payload: favorites });

export default store;
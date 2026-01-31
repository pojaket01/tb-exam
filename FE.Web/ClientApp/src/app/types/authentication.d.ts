type UserViewModel = { username: string }

type UserLoginViewModel = {
  password: string
} & UserViewModel

type UserRegisterViewModel = {
  password: string
  confirmPassword: string
} & UserViewModel


export { UserViewModel, UserLoginViewModel, UserRegisterViewModel }
